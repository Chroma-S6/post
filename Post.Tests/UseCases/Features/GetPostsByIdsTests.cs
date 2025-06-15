using AutoMapper;
using Moq;
using Post.Domain.Entities;
using Post.Domain.Repositories.Interfaces;
using Post.Domain.Repositories.Interfaces.Read;
using Post.Domain.Repositories.Interfaces.Write;
using Post.UseCases.Features.GetPostByIds;
using Post.UseCases.Mappings;

namespace Post.Tests.UseCases.Features;

public class GetPostsByIdsTests
{
    private readonly GetProjectsByIdsHandler _handler;
    private readonly IMapper _mapper;
    private readonly Mock<IPostQueryRepository> _postRepositoryMock;

    public GetPostsByIdsTests()
    {
        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<PostMapping>();
            cfg.AddProfile<Data.Mappings.PostMapping>();
        });
        _mapper = new Mapper(config);
        _postRepositoryMock = new Mock<IPostQueryRepository>();
        _handler = new GetProjectsByIdsHandler(_postRepositoryMock.Object, _mapper);
    }

    [Fact]
    public async Task GetPostsByIds_EmptyList_ReturnsEmptyList()
    {
        // Arrange
        var request = new GetPostsByIdsRequest(new List<Guid>());
        _postRepositoryMock.Setup(x => x.GetPostsByIds(It.IsAny<IEnumerable<Guid>>()))
            .ReturnsAsync(new List<PostEntity>());

        // Act
        var response = await _handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.NotNull(response.Entities);
        Assert.Empty(response.Entities);
    }

    [Fact]
    public async Task GetPostsByIds_Success_ReturnsPosts()
    {
        // Arrange
        var postId1 = Guid.NewGuid();
        var postId2 = Guid.NewGuid();

        var posts = new List<PostEntity>
        {
            new()
            {
                Id = postId1,
                Caption = "Test Content 1",
                OwnerUserId = "User1"
            },
            new()
            {
                Id = postId2,
                Caption = "Test Content 2",
                OwnerUserId = "User2"
            }
        };

        _postRepositoryMock.Setup(x => x.GetPostsByIds(It.IsAny<IEnumerable<Guid>>()))
            .ReturnsAsync(posts);

        var request = new GetPostsByIdsRequest(new List<Guid> { postId1, postId2 });

        // Act
        var response = await _handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.NotNull(response.Entities);
        Assert.Equal(2, response.Entities.Count());

        var responseList = response.Entities.ToList();
        Assert.Equal(postId1, responseList[0].Id);
        Assert.Equal("Test Content 1", responseList[0].Caption);
        Assert.Equal("User1", responseList[0].OwnerUserId);

        Assert.Equal(postId2, responseList[1].Id);
        Assert.Equal("Test Content 2", responseList[1].Caption);
        Assert.Equal("User2", responseList[1].OwnerUserId);
    }

    [Fact]
    public async Task GetPostsByIds_SomePostsNotFound_ReturnsOnlyFoundPosts()
    {
        // Arrange
        var postId1 = Guid.NewGuid();
        var postId2 = Guid.NewGuid();

        var posts = new List<PostEntity>
        {
            new()
            {
                Id = postId1,
                Caption = "Test Content 1",
                OwnerUserId = "User1"
            }
        };

        _postRepositoryMock.Setup(x => x.GetPostsByIds(It.IsAny<IEnumerable<Guid>>()))
            .ReturnsAsync(posts);

        var request = new GetPostsByIdsRequest(new List<Guid> { postId1, postId2 });

        // Act
        var response = await _handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.NotNull(response.Entities);
        Assert.Single(response.Entities);

        var responseList = response.Entities.ToList();
        Assert.Equal(postId1, responseList[0].Id);
        Assert.Equal("Test Content 1", responseList[0].Caption);
        Assert.Equal("User1", responseList[0].OwnerUserId);
    }
}