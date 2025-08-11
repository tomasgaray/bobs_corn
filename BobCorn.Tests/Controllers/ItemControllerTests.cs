using AutoFixture;
using BobCorn.Domain.Entities;
using BobCorn.Handles.Commands;
using BobCorn.WebApi.Controllers;
using FakeItEasy;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace BobCorn.Tests.Controllers;

public class ItemControllerTests
{

    private IMediator _mediator = null!;
    private ItemController _controller = null!;
    private Fixture _fixture = new();

    [SetUp]
    public void SetUp()
    {
        _mediator = A.Fake<IMediator>();
        _controller = new ItemController(_mediator);
    }


    [Test]
    public async Task Get_ReturnsOk_WhenItemsExists()
    {
        //Arrage
        var items = _fixture.CreateMany<Item>(5).ToList();

        A.CallTo(() => _mediator.Send(A<GetItemsCommand>.Ignored, A<CancellationToken>.Ignored))
         .Returns(items);

        //Act
        var result = await _controller.Get(CancellationToken.None);


        //Assert
        Assert.That(result, Is.InstanceOf<OkObjectResult>());

        var value = result as OkObjectResult;
        var valueAsList = value!.Value as List<Item>;
        Assert.That(value!.Value, Is.EqualTo(items));
        Assert.That(valueAsList.Count, Is.EqualTo(5));
    }

    [Test]
    public async Task Get_ReturnsOk_WhenItemsAreEmpty()
    {
        //Arrage
        var items = new List<Item>();

        A.CallTo(() => _mediator.Send(A<GetItemsCommand>.Ignored, A<CancellationToken>.Ignored))
         .Returns(items);

        //Act
        var result = await _controller.Get(CancellationToken.None);


        //Assert
        Assert.That(result, Is.InstanceOf<OkObjectResult>());

        var value = result as OkObjectResult;

        var valueAsList = value!.Value as List<Item>;
        Assert.That(valueAsList.Count, Is.EqualTo(0));
    }
}
