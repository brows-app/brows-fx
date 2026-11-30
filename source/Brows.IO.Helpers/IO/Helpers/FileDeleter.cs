using Domore.Logs;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Brows.IO.Helpers;

internal sealed class FileDeleter {
    private static readonly ILog Log = Logging.For(typeof(FileDeleter));

    public static Task Delete(FileInfo file, CancellationToken cancellationToken) {
        if (file is null) {
            throw new ArgumentNullException(nameof(file));
        }
        if (Log.Debug()) {
            Log.Debug(nameof(Delete) + " > " + file.FullName);
        }
        return Task.Run(cancellationToken: cancellationToken, action: () => {
            /*
             * Attempt the delete without checking existence first. Exists is also false when the attributes
             * can't be read, which would count an unreadable file as deleted. A missing file is not an error:
             * Delete ignores it, and a missing directory is caught below.
             */
            try {
                file.Delete();
            }
            catch (UnauthorizedAccessException exception) when (!Directory.Exists(file.FullName)) {
                if (Log.Info()) {
                    Log.Info(nameof(UnauthorizedAccessException) + " > " + file.FullName, exception);
                }
                try {
                    file.Attributes = FileAttributes.Normal;
                    file.Delete();
                }
                catch (FileNotFoundException) {
                }
                catch (DirectoryNotFoundException) {
                }
            }
            catch (FileNotFoundException) {
            }
            catch (DirectoryNotFoundException) {
            }
        });
    }
}
