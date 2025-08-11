using AutoFixture;
using BobCorn.Domain.Entities;
using BobCorn.Infrastructure;
using BobCorn.Infrastructure.Repositories;

namespace BobCorn.Tests.Repositories;

public class ClientRepositoryTests
{
    private BobCornDbContext _context = null!;
    private ClientRepository _repository = null!;
    private Fixture _fixture = new Fixture();

    [SetUp]
    public void SetUp()
    {
        _context = TestBobCornDbContext.Create();
        _repository = new ClientRepository(_context);
    }


    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
    }

    [Test]
    public async Task GetByEmail_ReturnsClient_WhenExists()
    {
        //Arrage
        string email = "tomasgaray07@gmail.com";
        var clientToBeAdded = _fixture.Build<Client>().With(x=> x.Email, email).Create();
        _context.Client.Add(clientToBeAdded);
        await _context.SaveChangesAsync();

        //Act
        var client = await _repository.GetByEmail(email, CancellationToken.None);

        //Assert
        Assert.That(client, Is.Not.Null);
        Assert.That(client.ClientId, Is.EqualTo(clientToBeAdded.ClientId));
        Assert.That(client.Email, Is.EqualTo(email));
    }

    [Test]
    public async Task GetByEmail_ReturnsNull_WhenNotExists()
    {
        //Arrage
        string email = "tomasgaray07@gmail.com";

        //Act
        var client = await _repository.GetByEmail(email, CancellationToken.None);

        //Assert
        Assert.That(client, Is.Null);
    }

    [Test]
    public async Task SignUp_ShouldCreateClientWhenEmailNotExists()
    {
        //Arrage
        string email = "tomasgaray07@gmail.com";

        //Act
        var client = await _repository.SignUp(email, CancellationToken.None);

        var newClientInDb = _context.Client.FirstOrDefault(x=> x.Email ==email);

        //Assert
        Assert.That(newClientInDb, Is.Not.Null);
        Assert.That(newClientInDb.Email, Is.EqualTo(client.Email));
        Assert.That(newClientInDb.ClientId, Is.EqualTo(client.ClientId));
    }



    [Test]
    public async Task SignUp_ShouldReturnClientWhenEmailExists()
    {
        //Arrage
        string email = "tomasgaray07@gmail.com";
        var clientToBeAdded = _fixture.Build<Client>().With(x => x.Email, email).Create();
        _context.Client.Add(clientToBeAdded);
        await _context.SaveChangesAsync();

        //Act
        await _repository.SignUp(email, CancellationToken.None);

        var newClientInDb = _context.Client.FirstOrDefault(x => x.Email == email);

        //Assert
        Assert.That(newClientInDb, Is.Not.Null);
        Assert.That(newClientInDb.Email, Is.EqualTo(clientToBeAdded.Email));
        Assert.That(newClientInDb.ClientId, Is.EqualTo(clientToBeAdded.ClientId));
    }
}
