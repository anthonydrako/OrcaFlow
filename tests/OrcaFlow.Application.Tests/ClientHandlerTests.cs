using AutoMapper;
using FluentAssertions;
using Moq;
using OrcaFlow.Application.Common.Mappings;
using OrcaFlow.Application.Features.Clients.Commands;
using OrcaFlow.Application.Features.Clients.Queries;
using OrcaFlow.Domain.Entities;
using OrcaFlow.Domain.Interfaces;
using Xunit;
//Testando a branch no github
namespace OrcaFlow.Application.Tests;

public class ClientHandlerTests
{
    private readonly IMapper _mapper;

    public ClientHandlerTests()
    {
        var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
        _mapper = config.CreateMapper();
    }

    [Fact]
    public async Task GetAllClients_ReturnsActiveClients()
    {
        // Arrange
        var clientRepo = new Mock<IClientRepository>();
        var clients = new List<Client>
        {
            Client.Create("Alice", "alice@test.com"),
            Client.Create("Bob", "bob@test.com")
        };
        clientRepo.Setup(r => r.GetActiveClientsAsync(default))
            .ReturnsAsync(clients);

        var handler = new GetAllClientsHandler(clientRepo.Object, _mapper);

        // Act
        var result = await handler.Handle(new GetAllClientsQuery(true), default);

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(c => c.Name == "Alice");
    }

    [Fact]
    public async Task CreateClient_ValidData_ShouldPersistAndReturn()
    {
        // Arrange
        var clientRepo = new Mock<IClientRepository>();
        var uow = new Mock<IUnitOfWork>();
        clientRepo.Setup(r => r.EmailExistsAsync(It.IsAny<string>(), null, default))
            .ReturnsAsync(false);

        var handler = new CreateClientHandler(clientRepo.Object, uow.Object, _mapper);
        var command = new CreateClientCommand("Test Client", "test@client.com", null, null, null, null);

        // Act
        var result = await handler.Handle(command, default);

        // Assert
        result.Name.Should().Be("Test Client");
        result.Email.Should().Be("test@client.com");
        clientRepo.Verify(r => r.AddAsync(It.IsAny<Client>(), default), Times.Once);
        uow.Verify(u => u.SaveChangesAsync(default), Times.Once);
    }
}
