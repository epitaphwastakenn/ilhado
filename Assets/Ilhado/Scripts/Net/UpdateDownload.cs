using System;
using System.IO;
using UnityEngine.Networking;

namespace Ilhado
{
    public sealed class UpdateDownload : DownloadHandlerScript
    {
        readonly string path;
        readonly long expected;
        readonly long resumeFrom;
        FileStream stream;

        public UnityWebRequest request;
        public long bytes { get; private set; }
        public string problem { get; private set; }

        public UpdateDownload(string target, long size, long existing) : base(new byte[1 << 18])
        {
            path = target;
            expected = size;
            resumeFrom = existing;
            bytes = existing;
        }

        protected override bool ReceiveData(byte[] data, int length)
        {
            if (request == null || data == null) return false;
            long code = request.responseCode;
            if (code != 200 && code != 206) return true;
            try
            {
                if (stream == null)
                {
                    bool resumed = code == 206 && resumeFrom > 0;
                    stream = new FileStream(path, resumed ? FileMode.Open : FileMode.Create, FileAccess.Write, FileShare.Read, 1 << 18);
                    bytes = resumed ? resumeFrom : 0;
                    stream.Seek(bytes, SeekOrigin.Begin);
                }
                if (bytes + length > expected)
                {
                    problem = "o arquivo recebido é maior que o esperado";
                    return false;
                }
                stream.Write(data, 0, length);
                bytes += length;
                return true;
            }
            catch (Exception exception)
            {
                problem = exception.Message;
                return false;
            }
        }

        public void Finish()
        {
            if (stream == null) return;
            stream.Dispose();
            stream = null;
        }

        protected override float GetProgress() => expected > 0 ? (float)((double)bytes / expected) : 0f;
    }
}
