using System.ComponentModel.DataAnnotations;

namespace GodApi.Api.Models.Requests
{
    /// <summary>
    /// 基础请求VO抽象类
    /// </summary>
    public abstract class BaseRequestVo
    {
        /// <summary>
        /// 验证请求对象
        /// </summary>
        /// <returns>验证结果，返回null表示验证通过</returns>
        public virtual ValidationResult Validate()
        {
            var validationResults = new List<ValidationResult>();
            var validationContext = new ValidationContext(this);

            // 使用DataAnnotations进行验证
            if (!Validator.TryValidateObject(this, validationContext, validationResults, true))
            {
                // 如果有验证错误，返回第一个错误
                return validationResults.FirstOrDefault();
            }

            return null;
        }
    }
}