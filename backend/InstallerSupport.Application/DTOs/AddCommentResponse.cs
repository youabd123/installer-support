namespace InstallerSupport.Application.DTOs;

public class AddCommentResponse
{
    public int CommentId { get; set; }
    public int SupportCaseId { get; set; }
    public int UserId { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}