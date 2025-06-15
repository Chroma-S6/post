using AutoMapper;
using Common;
using Common.Testing;
using MassTransit;
using Moq;
using Post.Domain.Entities;
using Post.Domain.Repositories.Interfaces;
using Post.Domain.Repositories.Interfaces.Write;
using Post.UseCases.Features.SavePost;
using Post.UseCases.Mappings;

namespace Post.Tests.UseCases.Features;

public class SavePostTests
{
    private const string UserId = "RandomUserId";
    private readonly MockAuthenticationUtility _authenticationUtility;
    private readonly SavePostHandler _handler;
    private readonly Mock<IPostCommandRepository> _postRepositoryMock;
    private readonly Mock<IPublishEndpoint> _publishEndpointMock;

    public SavePostTests()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<PostMapping>();
            cfg.AddProfile<Data.Mappings.PostMapping>();
        });
        var mapper = new Mapper(config);
        _authenticationUtility = new MockAuthenticationUtility(UserId);
        _postRepositoryMock = new Mock<IPostCommandRepository>();
        _publishEndpointMock = new Mock<IPublishEndpoint>();
        _postRepositoryMock.Setup(x => x.CreatePost(It.IsAny<PostEntity>()))
            .Returns<PostEntity>(_ => Task.FromResult<Guid?>(Guid.NewGuid()));
        _handler = new SavePostHandler(_postRepositoryMock.Object, mapper, _authenticationUtility,
            _publishEndpointMock.Object);
    }

    [Fact]
    public async Task SavePost_NotAuthenticated_ReturnsUserError()
    {
        var request = new SavePostRequest(Guid.NewGuid(), "Random Text");
        _authenticationUtility.SetUnauthenticated();

        var response = await _handler.Handle(request, CancellationToken.None);

        Assert.Equal(FailureType.User, response.FailureType);
        Assert.Contains("No user found.", response.FailureReasons ?? []);
        _authenticationUtility.ResetUnauthenticated();
    }

    [Fact]
    public async Task SavePost_DatabaseFailure_ReturnsServerError()
    {
        _postRepositoryMock.Setup(x => x.CreatePost(It.IsAny<PostEntity>()))
            .Returns<PostEntity>(_ => Task.FromResult<Guid?>(null));
        var request = new SavePostRequest(Guid.NewGuid(), "Random Text");

        var response = await _handler.Handle(request, CancellationToken.None);

        Assert.Equal(FailureType.Server, response.FailureType);
        Assert.Contains("Database failure", response.FailureReasons ?? []);
    }

    [Fact]
    public async Task SavePost_Success()
    {
        var request = new SavePostRequest(Guid.NewGuid(), "Random Text");


        var response = await _handler.Handle(request, CancellationToken.None);

        Assert.Null(response.FailureType);
        Assert.Null(response.FailureReasons);
    }
}