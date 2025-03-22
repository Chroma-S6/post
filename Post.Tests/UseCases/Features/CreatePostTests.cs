using AutoMapper;
using Common;
using Common.Testing;
using Moq;
using Post.Domain.Entities;
using Post.Domain.Repositories.Interfaces;
using Post.UseCases.Features.CreatePost;
using Post.UseCases.Mappings;
using Range = System.Range;

namespace Post.Tests.UseCases.Features;

public class CreatePostTests
{
    private const string UserId = "RandomUserId";
    private CreatePostHandler _handler;
    private readonly Mock<IPostRepository> _postRepositoryMock;
    private readonly MockAuthenticationUtility _authenticationUtlity;

    public CreatePostTests()
    {
        var config = new MapperConfiguration(cfg => { cfg.AddProfile<PostMapping>(); });
        var mapper = new Mapper(config);
        var validator = new CreatePostRequestValidator();
        _authenticationUtlity = new MockAuthenticationUtility(UserId);
        _postRepositoryMock = new Mock<IPostRepository>();
        _postRepositoryMock.Setup(x => x.CreatePost(It.IsAny<PostEntity>()))
            .Returns<PostEntity>(_ => Task.FromResult<Guid?>(Guid.NewGuid()));
        _handler = new CreatePostHandler(_postRepositoryMock.Object, mapper, _authenticationUtlity, validator);
    }

    [Fact]
    public async Task CreatePost_TextContentTooLarge_ReturnsUserError()
    {
        var request = new CreatePostRequest(Guid.NewGuid(), String.Concat(Enumerable.Range(0, 2201).Select(_ => "x")));

        var response = await _handler.Handle(request, CancellationToken.None);

        Assert.Equal(FailureType.User, response.FailureType);
        Assert.Contains("The length of 'Text Content' must be 2200 characters or fewer. You entered 2201 characters.",
            response.FailureReasons ?? []);
    }

    [Fact]
    public async Task CreatePost_EmptyParameters_ReturnsUserError()
    {
        var request = new CreatePostRequest(Guid.Empty, "");

        var response = await _handler.Handle(request, CancellationToken.None);

        Assert.Equal(FailureType.User, response.FailureType);
        Assert.Contains("Id cannot be empty", response.FailureReasons ?? []);
        Assert.Contains("'Text Content' must not be empty.", response.FailureReasons ?? []);
    }

    [Fact]
    public async Task CreatePost_NotAuthenticated_ReturnsUserError()
    {
        var request = new CreatePostRequest(Guid.NewGuid(), "Random Text");
        _authenticationUtlity.SetUnauthenticated();

        var response = await _handler.Handle(request, CancellationToken.None);

        Assert.Equal(FailureType.User, response.FailureType);
        Assert.Contains("No user found.", response.FailureReasons ?? []);
        _authenticationUtlity.ResetUnauthenticated();
    }

    [Fact]
    public async Task CreatePost_DatabaseFailure_ReturnsServerError()
    {
        _postRepositoryMock.Setup(x => x.CreatePost(It.IsAny<PostEntity>()))
            .Returns<PostEntity>(_ => Task.FromResult<Guid?>(null));
        var request = new CreatePostRequest(Guid.NewGuid(), "Random Text");

        var response = await _handler.Handle(request, CancellationToken.None);

        Assert.Equal(FailureType.Server, response.FailureType);
        Assert.Contains("Database failure", response.FailureReasons ?? []);
    }

    [Fact]
    public async Task CreatePost_Success()
    {
        var request = new CreatePostRequest(Guid.NewGuid(), "Random Text");


        var response = await _handler.Handle(request, CancellationToken.None);

        Assert.Null(response.FailureType);
        Assert.Empty(response.FailureReasons ?? []);
    }
}