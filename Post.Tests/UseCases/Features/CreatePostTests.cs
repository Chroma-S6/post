using AutoMapper;
using Common;
using Common.Testing;
using Moq;
using Post.Domain.Entities;
using Post.Domain.Repositories.Interfaces;
using Post.UseCases.Features.CreatePost;
using Post.UseCases.Mappings;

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
        _handler = new CreatePostHandler(_postRepositoryMock.Object, mapper, _authenticationUtlity, validator);
    }

    [Fact]
    public async Task CreatePost_NotAuthenticated_ReturnsError()
    {
        var request = new CreatePostRequest(Guid.NewGuid(), "Random Text");
        _postRepositoryMock.Setup(x => x.CreatePost(It.IsAny<PostEntity>()))
            .Returns<PostEntity>(_ => Task.FromResult<Guid?>(Guid.NewGuid()));
        _authenticationUtlity.SetUnauthenticated();


        var response = await _handler.Handle(request, CancellationToken.None);


        Assert.Equal(FailureType.User, response.FailureType);
        Assert.Contains("No user found.", response.FailureReasons ?? []);
        _authenticationUtlity.ResetUnauthenticated();
    }
}