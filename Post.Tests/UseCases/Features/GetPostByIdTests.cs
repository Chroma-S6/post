using AutoMapper;
using Common;
using Moq;
using Post.Domain.Entities;
using Post.Domain.Repositories.Interfaces;
using Post.Domain.Repositories.Interfaces.Read;
using Post.Domain.Repositories.Interfaces.Write;
using Post.UseCases.Features.GetPostById;
using Post.UseCases.Mappings;

namespace Post.Tests.UseCases.Features;

public class GetPostByIdTests
{
    private readonly GetPostByIdHandler _handler;
    private readonly Mock<IPostQueryRepository> _postRepositoryMock;

    public GetPostByIdTests()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<PostMapping>();
            cfg.AddProfile<Data.Mappings.PostMapping>();
        });
        var mapper = new Mapper(config);
        _postRepositoryMock = new Mock<IPostQueryRepository>();
        _handler = new GetPostByIdHandler(_postRepositoryMock.Object, mapper);
    }

    [Fact]
    public async Task GetPostById_PostNotFound_ReturnsNotFound()
    {
        // Arrange
        var request = new GetPostByIdRequest(Guid.NewGuid());
        _postRepositoryMock.Setup(x => x.GetPostById(It.IsAny<Guid>()))
            .Returns<Guid>(_ => Task.FromResult<PostEntity?>(null));

        // Act
        var response = await _handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.Equal(FailureType.NotFound, response.FailureType);
        Assert.Contains("Post not found", response.FailureReasons ?? []);
    }

    [Fact]
    public async Task GetPostById_Success_ReturnsPost()
    {
        // Arrange
        var postId = Guid.NewGuid();
        var post = new PostEntity
        {
            Id = postId,
            Caption = "Test Content",
            OwnerUserId = "RandomUserId"
        };

        _postRepositoryMock.Setup(x => x.GetPostById(postId))
            .ReturnsAsync(post);

        var request = new GetPostByIdRequest(postId);

        // Act
        var response = await _handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.Null(response.FailureType);
        Assert.Null(response.FailureReasons);
        Assert.NotNull(response.Entity);
        Assert.Equal(postId, response.Entity.Id);
        Assert.Equal("Test Content", response.Entity.Caption);
        Assert.Equal("RandomUserId", response.Entity.OwnerUserId);
    }
}