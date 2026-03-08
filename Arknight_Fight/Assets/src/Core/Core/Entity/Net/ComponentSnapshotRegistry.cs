using System;
using System.Collections.Generic;
using Arch;
using Arch.Core.Extensions;
using Core.Core.Entity;
using Core.Entity;

namespace Core.Core.Attack
{
    /// <summary>
    /// 可扩展的组件快照编解码注册表。默认注册 Position/Rotation/ArchetypeInfo。
    /// 热更新可在启动时调用 Register 追加新组件，无需修改网络协议。
    /// </summary>
    public static class ComponentSnapshotRegistry
    {
        public struct ComponentSnapshot
        {
            public uint TypeId;
            public byte[] Data;
        }

        private interface IEntry
        {
            uint TypeId { get; }
            bool TryEncode(Arch.Core.Entity entity, List<ComponentSnapshot> output);
            bool TryDecode(Arch.Core.Entity entity, in ComponentSnapshot snapshot);
        }

        private sealed class Entry<T> : IEntry where T : struct
        {
            private readonly Func<T, byte[]> encoder;
            private readonly Func<byte[], T?> decoder;
            public uint TypeId { get; }

            public Entry(Func<T, byte[]> encoder, Func<byte[], T?> decoder)
            {
                this.encoder = encoder ?? throw new ArgumentNullException(nameof(encoder));
                this.decoder = decoder ?? throw new ArgumentNullException(nameof(decoder));
                TypeId = (uint)ComponentRegistryExtensions.GetTypeId(typeof(T));
            }

            public bool TryEncode(Arch.Core.Entity entity, List<ComponentSnapshot> output)
            {
                if (!entity.Has<T>()) return false;
                var value = entity.Get<T>();
                var data = encoder(value);
                if (data == null) return false;
                output.Add(new ComponentSnapshot { TypeId = TypeId, Data = data });
                return true;
            }

            public bool TryDecode(Arch.Core.Entity entity, in ComponentSnapshot snapshot)
            {
                if (snapshot.TypeId != TypeId) return false;
                var value = decoder(snapshot.Data);
                if (!value.HasValue) return false;
                entity.Set(value.Value);
                return true;
            }
        }

        private static readonly List<IEntry> entries = new List<IEntry>();

        static ComponentSnapshotRegistry()
        {
            // 默认注册：PositionComponent
            Register<PositionComponent>(
                p =>
                {
                    var buffer = new byte[12];
                    WriteFloat(buffer, 0, p.Value.x);
                    WriteFloat(buffer, 4, p.Value.y);
                    WriteFloat(buffer, 8, p.Value.z);
                    return buffer;
                },
                bytes =>
                {
                    if (bytes == null || bytes.Length < 12) return null;
                    return new PositionComponent
                    {
                        Value = new UnityEngine.Vector3(
                            ReadFloat(bytes, 0),
                            ReadFloat(bytes, 4),
                            ReadFloat(bytes, 8))
                    };
                });

            // RotationComponent
            Register<RotationComponent>(
                r =>
                {
                    var buffer = new byte[16];
                    WriteFloat(buffer, 0, r.Value.x);
                    WriteFloat(buffer, 4, r.Value.y);
                    WriteFloat(buffer, 8, r.Value.z);
                    WriteFloat(buffer, 12, r.Value.w);
                    return buffer;
                },
                bytes =>
                {
                    if (bytes == null || bytes.Length < 16) return null;
                    return new RotationComponent
                    {
                        Value = new UnityEngine.Quaternion(
                            ReadFloat(bytes, 0),
                            ReadFloat(bytes, 4),
                            ReadFloat(bytes, 8),
                            ReadFloat(bytes, 12))
                    };
                });

            // ArchetypeInfoComponent
            Register<ArchetypeInfoComponent>(
                a =>
                {
                    var buffer = new byte[18];
                    buffer[0] = a.IsBoss ? (byte)1 : (byte)0;
                    WriteUInt64(buffer, 1, a.ArchetypeTokenId);
                    WriteUInt64(buffer, 9, a.ActorArchetypeTokenId);
                    buffer[17] = a.EnablePhysicsAtSpawn ? (byte)1 : (byte)0;
                    return buffer;
                },
                bytes =>
                {
                    if (bytes == null || bytes.Length < 18) return null;
                    return new ArchetypeInfoComponent
                    {
                        IsBoss = bytes[0] != 0,
                        ArchetypeTokenId = ReadUInt64(bytes, 1),
                        ActorArchetypeTokenId = ReadUInt64(bytes, 9),
                        EnablePhysicsAtSpawn = bytes[17] != 0
                    };
                });
        }

        public static void Register<T>(Func<T, byte[]> encoder, Func<byte[], T?> decoder) where T : struct
        {
            entries.Add(new Entry<T>(encoder, decoder));
        }

        public static void Collect(Arch.Core.Entity entity, List<ComponentSnapshot> output)
        {
            foreach (var entry in entries)
            {
                entry.TryEncode(entity, output);
            }
        }

        public static void Apply(Arch.Core.Entity entity, IReadOnlyList<ComponentSnapshot> snapshots)
        {
            if (snapshots == null) return;
            foreach (var snap in snapshots)
            {
                foreach (var entry in entries)
                {
                    if (entry.TryDecode(entity, snap))
                        break;
                }
            }
        }

        private static void WriteFloat(byte[] buffer, int offset, float value)
        {
            var bytes = BitConverter.GetBytes(value);
            Buffer.BlockCopy(bytes, 0, buffer, offset, 4);
        }

        private static float ReadFloat(byte[] buffer, int offset)
        {
            return BitConverter.ToSingle(buffer, offset);
        }

        private static void WriteUInt64(byte[] buffer, int offset, ulong value)
        {
            var bytes = BitConverter.GetBytes(value);
            Buffer.BlockCopy(bytes, 0, buffer, offset, 8);
        }

        private static ulong ReadUInt64(byte[] buffer, int offset)
        {
            return BitConverter.ToUInt64(buffer, offset);
        }
    }
}
