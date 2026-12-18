using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Appwrite.Models;
using Appwrite.Enums;

namespace Appwrite.Services
{
    public class Sandboxes : Service
    {
        public Sandboxes(Client client) : base(client)
        {
        }

        /// <para>
        /// List the sandboxes of the project. URLs are left out of the list; get a
        /// sandbox to read its URL.
        /// </para>
        /// </summary>
        public Task<Models.SandboxList> List(List<string>? queries = null, bool? total = null)
        {
            var apiPath = "/sandboxes";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "queries", queries },
                { "total", total }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.SandboxList Convert(Dictionary<string, object> it)
            {
                return Models.SandboxList.From(map: it);
            }

            return _client.Call<Models.SandboxList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Create an isolated sandbox and wait until it is ready. Every sandbox runs
        /// the same prepared image, with Node.js, Bun, Deno, Python, Go and Rust
        /// installed through mise, and the Appwrite CLI, git, gh and common build
        /// tools. Then run commands in it with create execution, manage its files, and
        /// start background processes and terminals. Variables are set in the
        /// environment of everything the sandbox runs. A sandbox is stopped after
        /// `idleTimeout` seconds without traffic: its files, including packages
        /// installed anywhere in it, are saved and the sandbox starts again on the
        /// next call that uses it. Running processes do not survive a stop.
        /// </para>
        /// </summary>
        public Task<Models.Sandbox> Create(string sandboxId, string? specification = null, long? timeout = null, long? idleTimeout = null, object? variables = null)
        {
            var apiPath = "/sandboxes";

            var apiParameters = new Dictionary<string, object?>()
            {
                { "sandboxId", sandboxId },
                { "specification", specification },
                { "timeout", timeout },
                { "idleTimeout", idleTimeout },
                { "variables", variables }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Sandbox Convert(Dictionary<string, object> it)
            {
                return Models.Sandbox.From(map: it);
            }

            return _client.Call<Models.Sandbox>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a sandbox by its unique ID, including its current status and URL. A
        /// sandbox removed by its idle timeout is no longer found.
        /// </para>
        /// </summary>
        public Task<Models.Sandbox> Get(string sandboxId)
        {
            if (sandboxId == "")
            {
                throw new AppwriteException("Missing required parameter: \"sandboxId\"");
            }

            var apiPath = "/sandboxes/{sandboxId}"
                .Replace("{sandboxId}", Client.EncodePath(sandboxId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.Sandbox Convert(Dictionary<string, object> it)
            {
                return Models.Sandbox.From(map: it);
            }

            return _client.Call<Models.Sandbox>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Delete a sandbox, running or stopped. Its URL and the URLs of its exposed
        /// ports stop working immediately, and its files are discarded: a stopped
        /// sandbox's saved files can no longer be started from.
        /// </para>
        /// </summary>
        public Task<object> Delete(string sandboxId)
        {
            if (sandboxId == "")
            {
                throw new AppwriteException("Missing required parameter: \"sandboxId\"");
            }

            var apiPath = "/sandboxes/{sandboxId}"
                .Replace("{sandboxId}", Client.EncodePath(sandboxId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };



            return _client.Call<object>(
                method: "DELETE",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

        /// <para>
        /// Run a shell command in a sandbox and wait for it to exit. The command runs
        /// through `/bin/sh -c` in the workspace directory, with the sandbox's
        /// variables. One execution runs at a time per sandbox; for commands that
        /// should run alongside each other, keep running, or stream their output as it
        /// is written, start a process instead.
        /// </para>
        /// </summary>
        public Task<Models.SandboxExecution> CreateExecution(string sandboxId, string command, long? timeout = null)
        {
            if (sandboxId == "")
            {
                throw new AppwriteException("Missing required parameter: \"sandboxId\"");
            }

            var apiPath = "/sandboxes/{sandboxId}/executions"
                .Replace("{sandboxId}", Client.EncodePath(sandboxId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "command", command },
                { "timeout", timeout }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.SandboxExecution Convert(Dictionary<string, object> it)
            {
                return Models.SandboxExecution.From(map: it);
            }

            return _client.Call<Models.SandboxExecution>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// List the files and directories in a directory of a sandbox's workspace.
        /// </para>
        /// </summary>
        public Task<Models.SandboxFileList> ListFiles(string sandboxId, string? @path = null)
        {
            if (sandboxId == "")
            {
                throw new AppwriteException("Missing required parameter: \"sandboxId\"");
            }

            var apiPath = "/sandboxes/{sandboxId}/files"
                .Replace("{sandboxId}", Client.EncodePath(sandboxId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "path", @path }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.SandboxFileList Convert(Dictionary<string, object> it)
            {
                return Models.SandboxFileList.From(map: it);
            }

            return _client.Call<Models.SandboxFileList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Upload a file into a sandbox's workspace, creating its parent directories
        /// and replacing a file already at the path. Files are limited to 5 MB; for
        /// larger files, download them from inside the sandbox with an execution.
        /// </para>
        /// </summary>
        public Task<Models.SandboxFile> CreateFile(string sandboxId, string @path, InputFile file, Action<UploadProgress>? onProgress = null)
        {
            if (sandboxId == "")
            {
                throw new AppwriteException("Missing required parameter: \"sandboxId\"");
            }

            var apiPath = "/sandboxes/{sandboxId}/files"
                .Replace("{sandboxId}", Client.EncodePath(sandboxId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "path", @path },
                { "file", file }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "multipart/form-data" },
                { "accept", "application/json" }
            };


            static Models.SandboxFile Convert(Dictionary<string, object> it)
            {
                return Models.SandboxFile.From(map: it);
            }

            string? idParamName = null;

            var paramName = "file";

            return _client.ChunkedUpload(
                apiPath,
                apiHeaders,
                apiParameters,
                Convert,
                paramName,
                idParamName,
                onProgress,
                method: "POST");
        }

        /// <para>
        /// Delete a file from a sandbox's workspace. A directory is deleted with
        /// everything in it.
        /// </para>
        /// </summary>
        public Task<object> DeleteFile(string sandboxId, string @path)
        {
            if (sandboxId == "")
            {
                throw new AppwriteException("Missing required parameter: \"sandboxId\"");
            }

            var apiPath = "/sandboxes/{sandboxId}/files"
                .Replace("{sandboxId}", Client.EncodePath(sandboxId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "path", @path }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };



            return _client.Call<object>(
                method: "DELETE",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

        /// <para>
        /// Download a file from a sandbox's workspace. Files are limited to 50 MB; for
        /// larger files, upload them from inside the sandbox with an execution.
        /// </para>
        /// </summary>
        public Task<byte[]> GetFileDownload(string sandboxId, string @path)
        {
            if (sandboxId == "")
            {
                throw new AppwriteException("Missing required parameter: \"sandboxId\"");
            }

            var apiPath = "/sandboxes/{sandboxId}/files/download"
                .Replace("{sandboxId}", Client.EncodePath(sandboxId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "path", @path }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "*/*" }
            };



            return _client.Call<byte[]>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

        /// <para>
        /// Create a new sandbox from the files of an existing one, and wait until it
        /// is ready. The fork starts with every file the source sandbox has at the
        /// moment of the call, including packages installed anywhere in it, and runs
        /// with the same size, timeouts and variables. From then on the two are
        /// independent: changes in one never reach the other. A running source keeps
        /// running: its files are saved first, which pauses new requests to it for a
        /// moment. A stopped source is forked from the files it saved when it stopped.
        /// Running processes are not copied, and the fork gets its own URL and preview
        /// URLs.
        /// </para>
        /// </summary>
        public Task<Models.Sandbox> CreateFork(string sandboxId, string? forkId = null)
        {
            if (sandboxId == "")
            {
                throw new AppwriteException("Missing required parameter: \"sandboxId\"");
            }

            var apiPath = "/sandboxes/{sandboxId}/forks"
                .Replace("{sandboxId}", Client.EncodePath(sandboxId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "forkId", forkId }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Sandbox Convert(Dictionary<string, object> it)
            {
                return Models.Sandbox.From(map: it);
            }

            return _client.Call<Models.Sandbox>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// List a sandbox's ports: those something listens on, such as a dev server,
        /// and those exposed to the internet, each exposed one with its public URL.
        /// Nothing has to be declared: a server shows up as soon as it listens. A port
        /// is reachable from the internet only once it is exposed. Like an execution,
        /// this answers 409 while another execution runs.
        /// </para>
        /// </summary>
        public Task<Models.SandboxPortList> ListPorts(string sandboxId)
        {
            if (sandboxId == "")
            {
                throw new AppwriteException("Missing required parameter: \"sandboxId\"");
            }

            var apiPath = "/sandboxes/{sandboxId}/ports"
                .Replace("{sandboxId}", Client.EncodePath(sandboxId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.SandboxPortList Convert(Dictionary<string, object> it)
            {
                return Models.SandboxPortList.From(map: it);
            }

            return _client.Call<Models.SandboxPortList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Expose a port of a sandbox to the internet, such as a dev server's. The
        /// port gets its own public URL, which anyone can open, and which reaches only
        /// this port. A sandbox's ports are closed until exposed. Nothing has to
        /// listen on the port yet, and the URL stays the same while the sandbox is
        /// stopped and started again. Delete the port to close it.
        /// </para>
        /// </summary>
        public Task<Models.SandboxPort> CreatePort(string sandboxId, long port)
        {
            if (sandboxId == "")
            {
                throw new AppwriteException("Missing required parameter: \"sandboxId\"");
            }

            var apiPath = "/sandboxes/{sandboxId}/ports"
                .Replace("{sandboxId}", Client.EncodePath(sandboxId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "port", port }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.SandboxPort Convert(Dictionary<string, object> it)
            {
                return Models.SandboxPort.From(map: it);
            }

            return _client.Call<Models.SandboxPort>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Close an exposed port of a sandbox. Its URL stops working within seconds
        /// and is never handed out again: exposing the port again gives it a new URL.
        /// Whatever listens on the port keeps running inside the sandbox.
        /// </para>
        /// </summary>
        public Task<object> DeletePort(string sandboxId, long port)
        {
            if (sandboxId == "")
            {
                throw new AppwriteException("Missing required parameter: \"sandboxId\"");
            }

            var apiPath = "/sandboxes/{sandboxId}/ports/{port}"
                .Replace("{sandboxId}", Client.EncodePath(sandboxId))
                .Replace("{port}", Client.EncodePath(port));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };



            return _client.Call<object>(
                method: "DELETE",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

        /// <para>
        /// List the processes of a sandbox, running and exited. A sandbox keeps up to
        /// 32: the oldest exited ones are dropped to make room for new ones.
        /// </para>
        /// </summary>
        public Task<Models.SandboxProcessList> ListProcesses(string sandboxId)
        {
            if (sandboxId == "")
            {
                throw new AppwriteException("Missing required parameter: \"sandboxId\"");
            }

            var apiPath = "/sandboxes/{sandboxId}/processes"
                .Replace("{sandboxId}", Client.EncodePath(sandboxId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.SandboxProcessList Convert(Dictionary<string, object> it)
            {
                return Models.SandboxProcessList.From(map: it);
            }

            return _client.Call<Models.SandboxProcessList>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Start a process in a sandbox that runs in the background, alongside
        /// executions and other processes: a dev server, a watcher, a long build. Read
        /// what it writes with get process output, send it input, and delete it to
        /// stop it.
        /// 
        /// Set `pty` to run it on a terminal of `cols` by `rows`. Without a `command`,
        /// a terminal runs an interactive shell: type into it with create process
        /// input, draw its screen from get process output, and resize it with update
        /// process size.
        /// </para>
        /// </summary>
        public Task<Models.SandboxProcess> CreateProcess(string sandboxId, string? command = null, bool? pty = null, long? cols = null, long? rows = null)
        {
            if (sandboxId == "")
            {
                throw new AppwriteException("Missing required parameter: \"sandboxId\"");
            }

            var apiPath = "/sandboxes/{sandboxId}/processes"
                .Replace("{sandboxId}", Client.EncodePath(sandboxId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "command", command },
                { "pty", pty },
                { "cols", cols },
                { "rows", rows }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.SandboxProcess Convert(Dictionary<string, object> it)
            {
                return Models.SandboxProcess.From(map: it);
            }

            return _client.Call<Models.SandboxProcess>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Get a process of a sandbox, including whether it is still running and its
        /// exit code once it has exited.
        /// </para>
        /// </summary>
        public Task<Models.SandboxProcess> GetProcess(string sandboxId, string processId)
        {
            if (sandboxId == "")
            {
                throw new AppwriteException("Missing required parameter: \"sandboxId\"");
            }

            if (processId == "")
            {
                throw new AppwriteException("Missing required parameter: \"processId\"");
            }

            var apiPath = "/sandboxes/{sandboxId}/processes/{processId}"
                .Replace("{sandboxId}", Client.EncodePath(sandboxId))
                .Replace("{processId}", Client.EncodePath(processId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.SandboxProcess Convert(Dictionary<string, object> it)
            {
                return Models.SandboxProcess.From(map: it);
            }

            return _client.Call<Models.SandboxProcess>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Delete a process from a sandbox. A running process is killed first,
        /// together with everything it started. Its output can no longer be read
        /// afterwards.
        /// </para>
        /// </summary>
        public Task<object> DeleteProcess(string sandboxId, string processId)
        {
            if (sandboxId == "")
            {
                throw new AppwriteException("Missing required parameter: \"sandboxId\"");
            }

            if (processId == "")
            {
                throw new AppwriteException("Missing required parameter: \"processId\"");
            }

            var apiPath = "/sandboxes/{sandboxId}/processes/{processId}"
                .Replace("{sandboxId}", Client.EncodePath(sandboxId))
                .Replace("{processId}", Client.EncodePath(processId));

            var apiParameters = new Dictionary<string, object?>()
            {
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };



            return _client.Call<object>(
                method: "DELETE",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

        /// <para>
        /// Send input to a running process: written to its stdin, or typed into its
        /// terminal, where control characters such as `\u0003` for Ctrl+C reach it as
        /// keystrokes. Include the newline to submit a line.
        /// </para>
        /// </summary>
        public Task<object> CreateProcessInput(string sandboxId, string processId, string data)
        {
            if (sandboxId == "")
            {
                throw new AppwriteException("Missing required parameter: \"sandboxId\"");
            }

            if (processId == "")
            {
                throw new AppwriteException("Missing required parameter: \"processId\"");
            }

            var apiPath = "/sandboxes/{sandboxId}/processes/{processId}/input"
                .Replace("{sandboxId}", Client.EncodePath(sandboxId))
                .Replace("{processId}", Client.EncodePath(processId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "data", data }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };



            return _client.Call<object>(
                method: "POST",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!);

        }

        /// <para>
        /// Read what a process has written since `offset`, stdout and stderr together
        /// in the order written. With `wait`, the request waits up to that many
        /// seconds for output when there is none yet, so calling it in a loop from
        /// `nextOffset` streams the output as it is written. Once `running` is false
        /// and `data` is empty, everything has been read.
        /// </para>
        /// </summary>
        public Task<Models.SandboxProcessOutput> GetProcessOutput(string sandboxId, string processId, long? offset = null, long? wait = null)
        {
            if (sandboxId == "")
            {
                throw new AppwriteException("Missing required parameter: \"sandboxId\"");
            }

            if (processId == "")
            {
                throw new AppwriteException("Missing required parameter: \"processId\"");
            }

            var apiPath = "/sandboxes/{sandboxId}/processes/{processId}/output"
                .Replace("{sandboxId}", Client.EncodePath(sandboxId))
                .Replace("{processId}", Client.EncodePath(processId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "offset", offset },
                { "wait", wait }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "accept", "application/json" }
            };


            static Models.SandboxProcessOutput Convert(Dictionary<string, object> it)
            {
                return Models.SandboxProcessOutput.From(map: it);
            }

            return _client.Call<Models.SandboxProcessOutput>(
                method: "GET",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Resize the terminal of a running process, for example when the window
        /// showing it is resized. Programs running on it are told of the new size.
        /// </para>
        /// </summary>
        public Task<Models.SandboxProcess> UpdateProcessSize(string sandboxId, string processId, long cols, long rows)
        {
            if (sandboxId == "")
            {
                throw new AppwriteException("Missing required parameter: \"sandboxId\"");
            }

            if (processId == "")
            {
                throw new AppwriteException("Missing required parameter: \"processId\"");
            }

            var apiPath = "/sandboxes/{sandboxId}/processes/{processId}/size"
                .Replace("{sandboxId}", Client.EncodePath(sandboxId))
                .Replace("{processId}", Client.EncodePath(processId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "cols", cols },
                { "rows", rows }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.SandboxProcess Convert(Dictionary<string, object> it)
            {
                return Models.SandboxProcess.From(map: it);
            }

            return _client.Call<Models.SandboxProcess>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

        /// <para>
        /// Stop or start a sandbox. Stopping saves every file in the sandbox,
        /// including packages installed anywhere in it, then frees its compute. A stop
        /// answers at once with the sandbox `stopping`, and it becomes `stopped` when
        /// its files are saved; it cannot be started again until then. If the save
        /// fails, the sandbox keeps running and returns to `ready`. A stopped sandbox
        /// does not count toward your plan's running sandboxes. Starting brings it
        /// back with its files, variables and preview URLs, at a new sandbox URL.
        /// Running processes do not survive a stop. A stopped sandbox also starts by
        /// itself on the next call that runs a command, starts a process or works on
        /// its files. Calls on an existing process, and listing processes or ports,
        /// never start it: a stopped sandbox has no processes and no listening ports.
        /// </para>
        /// </summary>
        public Task<Models.Sandbox> UpdateStatus(string sandboxId, string status)
        {
            if (sandboxId == "")
            {
                throw new AppwriteException("Missing required parameter: \"sandboxId\"");
            }

            var apiPath = "/sandboxes/{sandboxId}/status"
                .Replace("{sandboxId}", Client.EncodePath(sandboxId));

            var apiParameters = new Dictionary<string, object?>()
            {
                { "status", status }
            };

            var apiHeaders = new Dictionary<string, string>()
            {
                { "X-Appwrite-Project", _client.GetConfig("project") },
                { "content-type", "application/json" },
                { "accept", "application/json" }
            };


            static Models.Sandbox Convert(Dictionary<string, object> it)
            {
                return Models.Sandbox.From(map: it);
            }

            return _client.Call<Models.Sandbox>(
                method: "PATCH",
                path: apiPath,
                headers: apiHeaders,
                parameters: apiParameters.Where(it => it.Value != null).ToDictionary(it => it.Key, it => it.Value)!,
                convert: Convert);

        }

    }
}
