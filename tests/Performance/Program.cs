using System;
using System.Threading.Tasks;
using BenchmarkDotNet.Running;
using GodApi.Tests.Performance;

namespace GodApi.Tests.Performance;

/// <summary>
/// 性能测试程序入口
/// 可以独立运行BenchmarkDotNet基准测试
/// </summary>
public class Program
{
    /// <summary>
    /// 主入口点
    /// </summary>
    /// <param name="args">命令行参数</param>
    /// <returns>异步任务</returns>
    public static async Task<int> Main(string[] args)
    {
        Console.WriteLine("GodApi VIP权益系统性能测试");
        Console.WriteLine("=========================================");

        try
        {
            if (args.Length > 0 && args[0].ToLower() == "benchmark")
            {
                Console.WriteLine("运行BenchmarkDotNet基准测试...");
                
                // 运行VIP权益基准测试
                var summary = BenchmarkRunner.Run<VipBenefitBenchmarks>();
                
                Console.WriteLine($"基准测试完成！");
                Console.WriteLine($"结果保存在: {summary.ResultsDirectoryPath}");
                
                return 0;
            }
            else
            {
                Console.WriteLine("使用说明:");
                Console.WriteLine("  dotnet run -- benchmark    运行BenchmarkDotNet基准测试");
                Console.WriteLine("");
                Console.WriteLine("对于完整的性能测试套件，请使用:");
                Console.WriteLine("  dotnet test --filter Category=Performance");
                
                return 0;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"错误: {ex.Message}");
            return 1;
        }
    }
}