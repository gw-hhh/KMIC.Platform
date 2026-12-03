using Kmic.BuildingBlocks.Application.Messaging;
using Kmic.BuildingBlocks.Application.UseCases;
using Kmic.Files.Contracts;

namespace Kmic.Files.Application.Attachments;

/// <summary>登记生成文件并设到期时间，同一文件 ID 重复登记直接成功</summary>
[SystemOnly]
[NotAudited("内部文件登记，初始状态记入文件历史")]
public sealed record RegisterGeneratedFileCommand(RegisterGeneratedFile Message) : ICommand;
