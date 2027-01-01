
namespace StocksHubApi.Dtos
{
    public record CommentResponseDto(
       int Id,
       string Title,
       string Content,
       DateTime CreatedOn 
    );
}