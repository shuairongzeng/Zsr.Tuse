using Zsr.Tuse.Application.DTOs;
using Zsr.Tuse.Services.Models;

namespace Zsr.Tuse.Application.Mappers;

/// <summary>
/// 搜索结果映射器
/// 负责在领域对象和DTO之间进行转换
/// </summary>
public static class SearchResultMapper
{
    /// <summary>
    /// 将服务层的TextSearchResult转换为应用层的SearchResultDto
    /// </summary>
    /// <param name="result">服务层搜索结果</param>
    /// <returns>应用层搜索结果DTO</returns>
    public static SearchResultDto ToDto(TextSearchResult result)
    {
        return new SearchResultDto
        {
            X = result.X,
            Y = result.Y,
            IsFound = result.IsFound,
            Confidence = result.Confidence,
            MatchedText = result.SearchedText
        };
    }

    /// <summary>
    /// 将应用层的SearchResultDto转换为服务层的TextSearchResult
    /// </summary>
    /// <param name="dto">应用层搜索结果DTO</param>
    /// <returns>服务层搜索结果</returns>
    public static TextSearchResult FromDto(SearchResultDto dto)
    {
        return new TextSearchResult(dto.X, dto.Y, dto.IsFound, dto.Confidence, dto.MatchedText);
    }
}