using MediatR;
using Microsoft.AspNetCore.Http;

namespace Post.UseCases.Features.UploadPost;

public record UploadPostRequest(Guid Id, IFormFile File) : IRequest<UploadPostResponse>;