using AutoMapper;
using Moq;
using Post.Domain.Entities;
using Post.Domain.Repositories.Interfaces;
using Post.Domain.Repositories.Interfaces.Read;
using Post.Domain.Repositories.Interfaces.Write;
using Post.UseCases.Features.GetPosts;
using Post.UseCases.Mappings;

namespace Post.Tests.UseCases.Features;

public class GetPostsTests
{
    private readonly GetPostsHandler _handler;
    private readonly IMapper _mapper;
    private readonly Mock<IPostQueryRepository> _postRepositoryMock;

    public GetPostsTests()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<PostMapping>();
            cfg.AddProfile<Data.Mappings.PostMapping>();
        });
        _mapper = new Mapper(config);
        _postRepositoryMock = new Mock<IPostQueryRepository>();
        _handler = new GetPostsHandler(_postRepositoryMock.Object, _mapper);
    }

    [Fact]
    public async Task GetPosts_EmptyList_ReturnsEmptyList()
    {
        // Arrange
        var request = new GetPostsRequest(10, 0);
        _postRepositoryMock.Setup(x => x.GetPosts(It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync(new List<PostEntity>());

        // Act
        var response = await _handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.NotNull(response.Entities);
        Assert.Empty(response.Entities);
    }

    [Fact]
    public async Task GetPosts_Success_ReturnsPosts()
    {
        // Arrange
        var posts = new List<PostEntity>
        {
            new()
            {
                Id = Guid.NewGuid(),
                Caption = "Test Content 1",
                OwnerUserId = "User1"
            },
            new()
            {
                Id = Guid.NewGuid(),
                Caption = "Test Content 2",
                OwnerUserId = "User2"
            }
        };

        _postRepositoryMock.Setup(x => x.GetPosts(It.IsAny<int>(), It.IsAny<int>()))
            .ReturnsAsync(posts);

        var request = new GetPostsRequest(10, 0);

        // Act
        var response = await _handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.NotNull(response.Entities);
        Assert.Equal(2, response.Entities.Count());

        var responseList = response.Entities.ToList();
        Assert.Equal(posts[0].Id, responseList[0].Id);
        Assert.Equal("Test Content 1", responseList[0].Caption);
        Assert.Equal("User1", responseList[0].OwnerUserId);

        Assert.Equal(posts[1].Id, responseList[1].Id);
        Assert.Equal("Test Content 2", responseList[1].Caption);
        Assert.Equal("User2", responseList[1].OwnerUserId);
    }

    [Fact]
    public async Task GetPosts_LimitAndOffset_CorrectlyPassed()
    {
        // Arrange
        var limit = 5;
        var offset = 10;

        _postRepositoryMock.Setup(x => x.GetPosts(limit, offset))
            .ReturnsAsync(new List<PostEntity>())
            .Verifiable();

        var request = new GetPostsRequest(limit, offset);

        // Act
        var response = await _handler.Handle(request, CancellationToken.None);

        // Assert
        _postRepositoryMock.Verify(x => x.GetPosts(limit, offset), Times.Once);
    }
}