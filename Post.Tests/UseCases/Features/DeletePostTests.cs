using AutoMapper;
using Common;
using Common.Testing;
using MassTransit;
using Moq;
using Post.Domain.Entities;
using Post.Domain.Entities.Write;
using Post.Domain.Repositories.Interfaces;
using Post.UseCases.Features.DeletePost;
using Post.UseCases.Mappings;

namespace Post.Tests.UseCases.Features;

public class DeletePostTests
{
    private const string UserId = "RandomUserId";
    private readonly MockAuthenticationUtility _authenticationUtlity;
    private readonly DeletePostHandler _handler;
    private readonly Mock<IPostRepository> _postRepositoryMock;
    private readonly Mock<IPublishEndpoint> _publishEndpointMock;

    public DeletePostTests()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<PostMapping>();
            cfg.AddProfile<Data.Mappings.PostMapping>();
        });
        var mapper = new Mapper(config);
        _authenticationUtlity = new MockAuthenticationUtility(UserId);
        _postRepositoryMock = new Mock<IPostRepository>();
        _publishEndpointMock = new Mock<IPublishEndpoint>();
        _postRepositoryMock.Setup(x => x.DeletePost(It.IsAny<Guid>()))
            .Returns<Guid>(_ => Task.FromResult(true));
        _handler = new DeletePostHandler(_postRepositoryMock.Object, mapper, _authenticationUtlity,
            _publishEndpointMock.Object);
    }

    [Fact]
    public async Task DeletePost_NotAuthenticated_ReturnsNotFound()
    {
        var request = new DeletePostRequest(Guid.NewGuid());
        _authenticationUtlity.SetUnauthenticated();

        var response = await _handler.Handle(request, CancellationToken.None);

        Assert.Equal(FailureType.NotFound, response.FailureType);
        Assert.Contains("Post not found", response.FailureReasons ?? []);
        _authenticationUtlity.ResetUnauthenticated();
    }

    [Fact]
    public async Task DeletePost_PostNotFound_ReturnsNotFound()
    {
        var request = new DeletePostRequest(Guid.NewGuid());
        _postRepositoryMock.Setup(x => x.GetPostById(It.IsAny<Guid>()))
            .Returns<Guid>(_ => Task.FromResult<PostWriteEntity?>(null));

        var response = await _handler.Handle(request, CancellationToken.None);

        Assert.Equal(FailureType.NotFound, response.FailureType);
        Assert.Contains("Post not found", response.FailureReasons ?? []);
    }

    [Fact]
    public async Task DeletePost_UserNotOwner_ReturnsNotFound()
    {
        var postId = Guid.NewGuid();
        var post = new PostWriteEntity
        {
            Id = postId,
            OwnerUserId = "DifferentUserId"
        };
        _postRepositoryMock.Setup(x => x.GetPostById(It.IsAny<Guid>()))
            .Returns<Guid>(_ => Task.FromResult<PostWriteEntity?>(post));

        var request = new DeletePostRequest(postId);

        var response = await _handler.Handle(request, CancellationToken.None);

        Assert.Equal(FailureType.NotFound, response.FailureType);
        Assert.Contains("Post not found", response.FailureReasons ?? []);
    }

    [Fact]
    public async Task DeletePost_DatabaseFailure_ReturnsServerError()
    {
        var postId = Guid.NewGuid();
        var post = new PostWriteEntity
        {
            Id = postId,
            OwnerUserId = UserId
        };
        _postRepositoryMock.Setup(x => x.GetPostById(It.IsAny<Guid>()))
            .Returns<Guid>(_ => Task.FromResult<PostWriteEntity?>(post));
        _postRepositoryMock.Setup(x => x.DeletePost(It.IsAny<Guid>()))
            .Returns<Guid>(_ => Task.FromResult(false));

        var request = new DeletePostRequest(postId);

        var response = await _handler.Handle(request, CancellationToken.None);

        Assert.Equal(FailureType.Server, response.FailureType);
        Assert.Contains("Database failure", response.FailureReasons ?? []);
    }

    [Fact]
    public async Task DeletePost_Success()
    {
        var postId = Guid.NewGuid();
        var post = new PostWriteEntity
        {
            Id = postId,
            OwnerUserId = UserId
        };
        _postRepositoryMock.Setup(x => x.GetPostById(It.IsAny<Guid>()))
            .Returns<Guid>(_ => Task.FromResult<PostWriteEntity?>(post));

        var request = new DeletePostRequest(postId);

        var response = await _handler.Handle(request, CancellationToken.None);

        Assert.Null(response.FailureType);
        Assert.Null(response.FailureReasons);
    }
}