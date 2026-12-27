// Copyright (c) 2026 John B. Shull. See LICENSE.md.
namespace FuzzPhyte.Utility.Analytics.WorkBench
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Threading;

    // Unity's Windows file APIs can fail at 260 characters even after a directory move succeeds.
    // Budget for the longest product filename (metadata.json) before staging or reserving a write.
    internal static class FPWorkbenchCachePaths
    {
        private const int DirectoryLimit = 259 - 1 - 13;
        private static bool TooLong(string directory, int extraCharacters = 0) =>
            Path.DirectorySeparatorChar == '\\' && directory.Length + extraCharacters > DirectoryLimit;

        internal static string Check(string directory, int extraCharacters = 0)
        {
            if (TooLong(directory, extraCharacters))
                throw new PathTooLongException("Workbench cannot safely publish this cache on Windows. Choose a shorter dedicated disk cache root outside Assets.");
            return directory;
        }

        // The short name is only a locator. Readers must verify the entire key in the metadata.
        internal static string Product(string parent, string prefix, string key, out bool compact)
        {
            string path = Path.Combine(parent, prefix + key);
            compact = TooLong(path);
            return compact ? Check(Path.Combine(parent, prefix.Substring(0, 2) + "-" + key.Substring(0, 24))) : path;
        }

        internal static string Staging(string parent, string prefix)
        {
            string id = Guid.NewGuid().ToString("N");
            string path = Path.Combine(parent, prefix + id);
            if (TooLong(path)) path = Check(Path.Combine(parent, ".t-" + id.Substring(0, 24)));
            if (Directory.Exists(path) || File.Exists(path)) throw new IOException("Cache staging path already exists.");
            return path;
        }
    }

    /// <summary>Per-entry coordination shared by explicitly managed datasets. Filesystem work runs only on workers.</summary>
    internal sealed class FPWorkbenchCacheBinding
    {
        private readonly FPWorkbenchDiskCacheStore store;
        private readonly string id;
        private readonly SemaphoreSlim writes = new SemaphoreSlim(1, 1);
        internal FPWorkbenchCacheBinding(FPWorkbenchDiskCacheStore store, string id) { this.store = store; this.id = id; }
        internal IDisposable Retain()
        {
            if (!store.TryPin(id, out var pin)) throw new IOException("Managed cache is no longer available; reopen it from the workbook's original source.");
            return pin;
        }
        internal Publication Begin(string directory, long estimatedBytes, CancellationToken token)
        {
            var pin = Retain(); bool entered = false;
            try {
                writes.Wait(token); entered = true;
                FPWorkbenchDiskCacheStore.ExtensionLease write = null;
                if (!Directory.Exists(directory)) write = store.ReserveExtensionAsync(id, estimatedBytes, token).GetAwaiter().GetResult();
                return new Publication(this, pin, write, directory, token);
            } catch { if (entered) writes.Release(); pin.Dispose(); throw; }
        }
        internal sealed class Publication : IDisposable
        {
            private FPWorkbenchCacheBinding owner;
            private readonly IDisposable pin;
            private readonly FPWorkbenchDiskCacheStore.ExtensionLease writer;
            private readonly string directory;
            private readonly CancellationToken token;
            internal Publication(FPWorkbenchCacheBinding owner, IDisposable pin, FPWorkbenchDiskCacheStore.ExtensionLease writer, string directory, CancellationToken token)
            { this.owner = owner; this.pin = pin; this.writer = writer; this.directory = directory; this.token = token; }
            internal void Complete(IEnumerable<string> files)
            {
                if (writer == null) return;
                var paths = files.Select(f => Path.GetRelativePath(writer.DirectoryPath, Path.Combine(directory, f)).Replace(Path.DirectorySeparatorChar, '/')).ToArray();
                writer.CommitAsync(paths).GetAwaiter().GetResult();
                token.ThrowIfCancellationRequested();
            }
            public void Dispose()
            {
                var current = Interlocked.Exchange(ref owner, null); if (current == null) return;
                writer?.Dispose(); current.writes.Release(); pin.Dispose();
            }
        }
    }
}
