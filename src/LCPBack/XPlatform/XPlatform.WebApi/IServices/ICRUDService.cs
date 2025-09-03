using XPlatform.WebApi.Dtos.Base;
using XPlatform.WebApi.Dtos.Projects;

namespace XPlatform.WebApi.IServices
{
    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="C">创建dto</typeparam>
    /// <typeparam name="U">更新dto</typeparam>
    /// <typeparam name="D">删除dto</typeparam>
    /// <typeparam name="DT">明细dto</typeparam>
    /// <typeparam name="RDT">明细返回dto</typeparam>
    /// <typeparam name="A">查询所有输入参数dto</typeparam>
    /// <typeparam name="RA">查询所有返回dto</typeparam>
    public interface ICRUDService<C,U,D,DT,RDT,A,RA>
        where C:class
        where U:class
        where D:class
        where DT:class
        where A:class
        where RA:class
    {
        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<ResOutput<bool>> CreateAsync(C input);

        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<ResOutput<bool>> UpdateAsync(U input);

        /// <summary>
        /// 删除
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<ResOutput<bool>> DeleteAsync(D input) {
            return Task.FromResult(new ResOutput<bool>
            {
                Code = Enums.BusinessCode.BusinessException,
                Msg = "默认实现",
                Data = false
            }); 
        }

        /// <summary>
        /// 获取详情
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<ResOutput<RDT>> GetAsync(DT input);

        /// <summary>
        /// 查询
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        Task<ResOutput<RA>> GetAllAsync(A input);
    }
}
