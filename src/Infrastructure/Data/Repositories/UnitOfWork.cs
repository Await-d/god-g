using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using GodApi.Domain.Repositories;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace GodApi.Infrastructure.Data.Repositories;

/// <summary>
/// 工作单元实现
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly GodApiDbContext _dbContext;
    private readonly IServiceProvider _serviceProvider;
    private readonly Dictionary<Guid, IDbContextTransaction> _transactions;
    private bool _disposed;
    
    /// <summary>
    /// 初始化工作单元
    /// </summary>
    /// <param name="dbContext">数据库上下文</param>
    /// <param name="serviceProvider">服务提供程序</param>
    public UnitOfWork(GodApiDbContext dbContext, IServiceProvider serviceProvider)
    {
        _dbContext = dbContext;
        _serviceProvider = serviceProvider;
        _transactions = new Dictionary<Guid, IDbContextTransaction>();
        _disposed = false;
    }
    
    /// <summary>
    /// 获取仓储
    /// </summary>
    public TRepository GetRepository<TRepository>()
    {
        return _serviceProvider.GetRequiredService<TRepository>();
    }
    
    /// <summary>
    /// 保存更改
    /// </summary>
    public int SaveChanges()
    {
        return _dbContext.SaveChanges();
    }
    
    /// <summary>
    /// 异步保存更改
    /// </summary>
    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.SaveChangesAsync(cancellationToken);
    }
    
    /// <summary>
    /// 开始事务
    /// </summary>
    public Guid BeginTransaction()
    {
        var transactionId = Guid.NewGuid();
        _transactions[transactionId] = _dbContext.Database.BeginTransaction();
        return transactionId;
    }
    
    /// <summary>
    /// 异步开始事务
    /// </summary>
    public async Task<Guid> BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        var transactionId = Guid.NewGuid();
        _transactions[transactionId] = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        return transactionId;
    }
    
    /// <summary>
    /// 提交事务
    /// </summary>
    public void CommitTransaction(Guid transactionId)
    {
        if (!_transactions.TryGetValue(transactionId, out var transaction))
        {
            throw new InvalidOperationException($"事务 {transactionId} 不存在");
        }
        
        try
        {
            transaction.Commit();
        }
        finally
        {
            transaction.Dispose();
            _transactions.Remove(transactionId);
        }
    }
    
    /// <summary>
    /// 异步提交事务
    /// </summary>
    public async Task CommitTransactionAsync(Guid transactionId, CancellationToken cancellationToken = default)
    {
        if (!_transactions.TryGetValue(transactionId, out var transaction))
        {
            throw new InvalidOperationException($"事务 {transactionId} 不存在");
        }
        
        try
        {
            await transaction.CommitAsync(cancellationToken);
        }
        finally
        {
            await transaction.DisposeAsync();
            _transactions.Remove(transactionId);
        }
    }
    
    /// <summary>
    /// 回滚事务
    /// </summary>
    public void RollbackTransaction(Guid transactionId)
    {
        if (!_transactions.TryGetValue(transactionId, out var transaction))
        {
            throw new InvalidOperationException($"事务 {transactionId} 不存在");
        }
        
        try
        {
            transaction.Rollback();
        }
        finally
        {
            transaction.Dispose();
            _transactions.Remove(transactionId);
        }
    }
    
    /// <summary>
    /// 异步回滚事务
    /// </summary>
    public async Task RollbackTransactionAsync(Guid transactionId, CancellationToken cancellationToken = default)
    {
        if (!_transactions.TryGetValue(transactionId, out var transaction))
        {
            throw new InvalidOperationException($"事务 {transactionId} 不存在");
        }
        
        try
        {
            await transaction.RollbackAsync(cancellationToken);
        }
        finally
        {
            await transaction.DisposeAsync();
            _transactions.Remove(transactionId);
        }
    }
    
    /// <summary>
    /// 释放资源
    /// </summary>
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
    
    /// <summary>
    /// 释放资源
    /// </summary>
    /// <param name="disposing">是否释放托管资源</param>
    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                // 释放所有事务
                foreach (var transaction in _transactions.Values)
                {
                    transaction.Dispose();
                }
                
                _transactions.Clear();
                _dbContext.Dispose();
            }
            
            _disposed = true;
        }
    }
    
    /// <summary>
    /// 析构函数
    /// </summary>
    ~UnitOfWork()
    {
        Dispose(false);
    }
} 