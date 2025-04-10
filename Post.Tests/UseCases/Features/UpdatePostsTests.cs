using AutoMapper;
using Common;
using Common.Testing;
using MassTransit;
using Moq;
using Post.Domain.Entities;
using Post.Domain.Repositories.Interfaces;
using Post.UseCases.Features.UpdatePost;
using Post.UseCases.Mappings;

namespace Post.Tests.UseCases.Features;

public class UpdatePostTests
{
    private const string UserId = "RandomUserId";
    private UpdatePostHandler _handler;
    private readonly Mock<IPostRepository> _postRepositoryMock;
    private readonly MockAuthenticationUtility _authenticationUtility;
    private readonly Mock<IPublishEndpoint> _publishEndpointMock;

    public UpdatePostTests()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<Post.UseCases.Mappings.PostMapping>();
            cfg.AddProfile<Post.Data.Mappings.PostMapping>();
        });
        var mapper = new Mapper(config);
        _authenticationUtility = new MockAuthenticationUtility(UserId);
        _publishEndpointMock = new Mock<IPublishEndpoint>();
        _postRepositoryMock = new Mock<IPostRepository>();
        _postRepositoryMock.Setup(x => x.UpdatePost(It.IsAny<PostEntity>()))
            .ReturnsAsync(true);
        _handler = new UpdatePostHandler(_postRepositoryMock.Object, mapper, _authenticationUtility, _publishEndpointMock.Object);

    }

    [Fact]
    public async Task UpdatePost_NotAuthenticated_ReturnsUserError()
    {
        // Arrange
        var request = new UpdatePostRequest(Guid.NewGuid(), "Updated Content");
        _authenticationUtility.SetUnauthenticated();

        // Act
        var response = await _handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.Equal(FailureType.User, response.FailureType);
        Assert.Contains("No user found.", response.FailureReasons ?? []);
        _authenticationUtility.ResetUnauthenticated();
    }

    [Fact]
    public async Task UpdatePost_PostNotFound_ReturnsUserError()
    {
        // Arrange
        var request = new UpdatePostRequest(Guid.NewGuid(), "Updated Content");
        _postRepositoryMock.Setup(x => x.GetPostById(It.IsAny<Guid>()))
            .ReturnsAsync((PostEntity?)null);

        // Act
        var response = await _handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.Equal(FailureType.User, response.FailureType);
        Assert.Contains("No user found.", response.FailureReasons ?? []);
    }

    [Fact]
    public async Task UpdatePost_UserNotOwner_ReturnsUserError()
    {
        // Arrange
        var postId = Guid.NewGuid();
        var post = new PostEntity
        {
            Id = postId,
            Caption = "Original Content",
            OwnerUserId = "DifferentUserId"
        };

        _postRepositoryMock.Setup(x => x.GetPostById(postId))
            .ReturnsAsync(post);

        var request = new UpdatePostRequest(postId, "Updated Content");

        // Act
        var response = await _handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.Equal(FailureType.User, response.FailureType);
        Assert.Contains("No user found.", response.FailureReasons ?? []);
    }

    [Fact]
    public async Task UpdatePost_DatabaseFailure_ReturnsServerError()
    {
        // Arrange
        var postId = Guid.NewGuid();
        var post = new PostEntity
        {
            Id = postId,
            Caption = "Original Content",
            OwnerUserId = UserId
        };

        _postRepositoryMock.Setup(x => x.GetPostById(postId))
            .ReturnsAsync(post);
        _postRepositoryMock.Setup(x => x.UpdatePost(It.IsAny<PostEntity>()))
            .ReturnsAsync(false);

        var request = new UpdatePostRequest(postId, "Updated Content");

        // Act
        var response = await _handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.Equal(FailureType.Server, response.FailureType);
        Assert.Contains("Database failure", response.FailureReasons ?? []);
    }

    [Fact]
    public async Task UpdatePost_Success()
    {
        // Arrange
        var postId = Guid.NewGuid();
        var post = new PostEntity
        {
            Id = postId,
            Caption = "Original Content",
            OwnerUserId = UserId
        };

        _postRepositoryMock.Setup(x => x.GetPostById(postId))
            .ReturnsAsync(post);

        var request = new UpdatePostRequest(postId, "Updated Content");

        // Act
        var response = await _handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.Null(response.FailureType);
        Assert.Null(response.FailureReasons);

        _postRepositoryMock.Verify(x => x.UpdatePost(It.Is<PostEntity>(p =>
            p.Id == postId &&
            p.Caption == "Updated Content" &&
            p.OwnerUserId == UserId)), Times.Once);
    }
}