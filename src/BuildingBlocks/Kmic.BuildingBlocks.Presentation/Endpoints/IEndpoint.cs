namespace Kmic.BuildingBlocks.Presentation.Endpoints;

/// <summary>端点契约：仅负责绑定请求、发消息并转出 HTTP 响应</summary>
public interface IEndpoint
{
    /// <summary>将当前端点映射到指定路由组</summary>
    void Map(IEndpointRouteBuilder group);
}
