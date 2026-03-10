using System.Collections.Generic;
using Core.Core.BuffV2.Event;

namespace Core.Core.BuffV2.Runtime
{
    public enum BuffDeferredCommandKind : byte
    {
        Apply = 1,
        Remove = 2
    }

    public readonly struct BuffDeferredCommand
    {
        public readonly BuffDeferredCommandKind Kind;
        public readonly LocalBuffApplyRequest ApplyRequest;
        public readonly LocalBuffRemoveRequest RemoveRequest;

        private BuffDeferredCommand(
            BuffDeferredCommandKind kind,
            LocalBuffApplyRequest applyRequest,
            LocalBuffRemoveRequest removeRequest)
        {
            Kind = kind;
            ApplyRequest = applyRequest;
            RemoveRequest = removeRequest;
        }

        public static BuffDeferredCommand FromApply(in LocalBuffApplyRequest request)
        {
            return new BuffDeferredCommand(BuffDeferredCommandKind.Apply, request, default);
        }

        public static BuffDeferredCommand FromRemove(in LocalBuffRemoveRequest request)
        {
            return new BuffDeferredCommand(BuffDeferredCommandKind.Remove, default, request);
        }
    }

    public sealed class BuffDeferredCommandBuffer
    {
        private readonly List<BuffDeferredCommand> commands = new List<BuffDeferredCommand>(16);

        public bool HasPending => commands.Count > 0;

        public void Enqueue(LocalBuffApplyRequest request)
        {
            commands.Add(BuffDeferredCommand.FromApply(in request));
        }

        public void Enqueue(LocalBuffRemoveRequest request)
        {
            commands.Add(BuffDeferredCommand.FromRemove(in request));
        }

        public void DrainTo(List<BuffDeferredCommand> output)
        {
            output.AddRange(commands);
            commands.Clear();
        }
    }
}
