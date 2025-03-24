using System;
using System.Threading;
using System.Threading.Tasks;

namespace GodApi.Domain.Repositories;

/// <summary>
/// 工作单元接口
/// </summary>
public interface IUnitOfWork : IDisposable
{
    /// <summary>
    /// 获取仓储
    /// </summary>
    /// <typeparam name="TRepository">仓储类型</typeparam>
    /// <returns>仓储实例</returns>
    TRepository GetRepository<TRepository>();
    
    /// <summary>
    /// 保存更改
    /// </summary>
    /// <returns>受影响的行数</returns>
    int SaveChanges();
    
    /// <summary>
    /// 异步保存更改
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>受影响的行数</returns>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 开始事务
    /// </summary>
    /// <returns>事务标识</returns>
    Guid BeginTransaction();
    
    /// <summary>
    /// 异步开始事务
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>事务标识</returns>
    Task<Guid> BeginTransactionAsync(CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 提交事务
    /// </summary>
    /// <param name="transactionId">事务标识</param>
    void CommitTransaction(Guid transactionId);
    
    /// <summary>
    /// 异步提交事务
    /// </summary>
    /// <param name="transactionId">事务标识</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task CommitTransactionAsync(Guid transactionId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 回滚事务
    /// </summary>
    /// <param name="transactionId">事务标识</param>
    void RollbackTransaction(Guid transactionId);
    
    /// <summary>
    /// 异步回滚事务
    /// </summary>
    /// <param name="transactionId">事务标识</param>
    /// <param name="cancellationToken">取消令牌</param>
    Task RollbackTransactionAsync(Guid transactionId, CancellationToken cancellationToken = default);
} 