using System;

namespace GodApi.Api.Models.Requests;

/// <summary>
/// 请求容器，用于接收前端发送的requestVo包装
/// </summary>
/// <typeparam name="T">请求类型</typeparam>
public class RequestContainer<T>
{
    /// <summary>
    /// 请求数据
    /// </summary>
    public T requestVo { get; set; }
}