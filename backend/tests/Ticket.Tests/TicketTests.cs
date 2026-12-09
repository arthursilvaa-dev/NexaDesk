using Ticket.Domain.Enums;
using TicketEntity = Ticket.Domain.Entities.Ticket;
namespace Ticket.Tests;

public class TicketTests
{
    [Fact]
    public void Should_Create_Ticket_When_Data_Is_Valid()
    {
        // Arrange
        var title = "Computador não liga";
        var description = "O computador não apresenta sinais de inicialização.";
        var priority = TicketPriority.High;
        var requesterId = Guid.NewGuid();

        //Act
        var ticket = new TicketEntity(title, description, priority, requesterId);

        // Assert
        Assert.Equal(title, ticket.Title);
        Assert.Equal(description, ticket.Description);
        Assert.Equal(priority, ticket.Priority);
        Assert.Equal(TicketStatus.Open, ticket.Status);
        Assert.NotEqual(Guid.Empty, ticket.Id);
        Assert.Equal(DateTimeKind.Utc, ticket.CreatedAt.Kind);
        Assert.Equal(requesterId, ticket.RequesterId);
    }

    [Fact]
    public void Should_Throw_Exception_When_Title_Is_Empty()
    {
        //Arrange - Preparação
        var description = "O computador não apresenta sinais de inicialização.";
        var priority = TicketPriority.High;
        var requesterId = Guid.NewGuid();

        //Act & Assert - Ação e Resultado esperado
        Assert.Throws<ArgumentException>(() => new TicketEntity("", description, priority, requesterId));
    }

    [Fact]
    public void Should_Throw_Exception_When_Description_Is_Empty()
    {
        // Arrange
        var title = "Computador não liga";
        var priority = TicketPriority.High;
        var requesterId = Guid.NewGuid();

        //Act & Assert
        Assert.Throws<ArgumentException>(() => new TicketEntity(title, "", priority, requesterId));
    }

    [Fact]
    public void Should_Throw_Exception_When_RequesterId_Is_Empty()
    {
        //Arrange
        var title = "Computador não liga";
        var description = "O computador não apresenta sinais de inicialização.";
        var priority = TicketPriority.High;
        var requesterId = Guid.Empty;

        //Act e Assert
        Assert.Throws<ArgumentException>(() => new TicketEntity(title, description, priority, requesterId));
    }

    [Fact]
    public void Should_Throw_Exception_When_Priority_Is_Invalid()
    {
        //Arrange
        var title = "Computador não liga";
        var description = "O computador não apresenta sinais de inicialização.";
        var requesterId = Guid.NewGuid();

        //Act e Assert
        Assert.Throws<ArgumentOutOfRangeException>(() => new TicketEntity(title, description,(TicketPriority)99, requesterId ));
    }

    [Fact]
    public void Should_Change_Status_To_InProgress_When_Ticket_Is_Open()
    {
        // Arrange
        var title = "Computador não liga";
        var description = "O computador não apresenta sinais de inicialização.";
        var priority = TicketPriority.High;
        var requesterId = Guid.NewGuid();

        //Act
        var ticket = new TicketEntity(title, description, priority, requesterId);
        
        //Chamando o método StartProgress() através da instância ticket.
        ticket.StartProgress();

        //Assert
        Assert.Equal(TicketStatus.InProgress, ticket.Status);
    }

    [Fact]
    public void Should_Throw_Exception_When_Ticket_Is_Not_Open()
    {
        // Arrange
        var title = "Computador não liga";
        var description = "O computador não apresenta sinais de inicialização.";
        var priority = TicketPriority.High;
        var requesterId = Guid.NewGuid();

        //Act
        var ticket = new TicketEntity(title, description, priority, requesterId);
        ticket.StartProgress();

        //Assert
        Assert.Throws<InvalidOperationException>(() => ticket.StartProgress());
    }

    [Fact]
    public void Should_Throw_Exception_When_Ticket_Is_Not_InProgress()
    {
        // Arrange
        var title = "Computador não liga";
        var description = "O computador não apresenta sinais de inicialização.";
        var priority = TicketPriority.High;
        var requesterId = Guid.NewGuid();

        //Act
        var ticket = new TicketEntity(title, description, priority, requesterId);


        //Assert
        Assert.Throws<InvalidOperationException>(() => ticket.Resolve());

    }

    [Fact]
    public void Should_Change_Status_To_Resolved_When_Ticket_Is_InProgress()
    {
        // Arrange
        var title = "Computador não liga";
        var description = "O computador não apresenta sinais de inicialização.";
        var priority = TicketPriority.High;
        var requesterId = Guid.NewGuid();

        //Act
        var ticket = new TicketEntity(title, description, priority, requesterId);
        ticket.StartProgress();
        ticket.Resolve();

        //Assert
        Assert.Equal(TicketStatus.Resolved, ticket.Status);
    }

    [Fact]
    public void Should_Change_Status_To_Closed_When_Ticket_Is_Resolved()
    {
        // Arrange
        var title = "Computador não liga";
        var description = "O computador não apresenta sinais de inicialização.";
        var priority = TicketPriority.High;
        var requesterId = Guid.NewGuid();

        //Act
        var ticket = new TicketEntity(title, description, priority, requesterId);
        ticket.StartProgress();
        ticket.Resolve();
        ticket.Close();

        //Assert
        Assert.Equal(TicketStatus.Closed, ticket.Status);
    }

    [Fact]
    public void Should_Throw_Exception_When_Ticket_Is_Not_Resolved()
    {
        // Arrange
        var title = "Computador não liga";
        var description = "O computador não apresenta sinais de inicialização.";
        var priority = TicketPriority.High;
        var requesterId = Guid.NewGuid();

        //Act
        var ticket = new TicketEntity(title, description, priority, requesterId);
        ticket.StartProgress();

        //Assert
        Assert.Throws<InvalidOperationException>(() => ticket.Close());
    }


    [Fact]
    public void Should_Change_Priority_When_Ticket_Is_Open()
    {
        // Arrange
        var ticket = new TicketEntity(
            "Computador não liga",
            "O computador não está iniciando.",
            TicketPriority.Low,
            Guid.NewGuid()
        );

        // Act
        ticket.ChangePriority(TicketPriority.High);

        // Assert
        Assert.Equal(TicketPriority.High, ticket.Priority);
    }

    [Fact]
    public void Should_Change_Priority_When_Ticket_Is_InProgress()
    {
        // Arrange
        var ticket = new TicketEntity(
            "Computador não liga",
            "O computador não está iniciando.",
            TicketPriority.Low,
            Guid.NewGuid()
        );

        ticket.StartProgress();

        // Act
        ticket.ChangePriority(TicketPriority.Critical);

        // Assert
        Assert.Equal(TicketPriority.Critical, ticket.Priority);
    }

    [Fact]
    public void Should_Throw_Exception_When_Ticket_Is_Resolved()
    {
        // Arrange
        var ticket = new TicketEntity(
            "Computador não liga",
            "O computador não está iniciando.",
            TicketPriority.Low,
            Guid.NewGuid()
        );

        ticket.StartProgress();
        ticket.Resolve();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => ticket.ChangePriority(TicketPriority.High)
        );
    }

    [Fact]
    public void Should_Throw_Exception_When_Ticket_Is_Closed()
    {
        // Arrange
        var ticket = new TicketEntity(
            "Computador não liga",
            "O computador não está iniciando.",
            TicketPriority.Low,
            Guid.NewGuid()
        );

        ticket.StartProgress();
        ticket.Resolve();
        ticket.Close();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(
            () => ticket.ChangePriority(TicketPriority.High)
        );
    }

    [Fact]
    public void Should_Throw_Exception_When_Changing_Priority_To_Invalid_Value()
    {
        // Arrange
        var ticket = new TicketEntity(
            "Computador não liga",
            "O computador não está iniciando.",
            TicketPriority.Low,
            Guid.NewGuid()
        );

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => ticket.ChangePriority((TicketPriority)99)
        );
    }

}
