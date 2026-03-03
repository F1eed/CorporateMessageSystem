using CorporateMessageSystem.Addressees;
using CorporateMessageSystem.Archivers;
using CorporateMessageSystem.Formatters;
using NSubstitute;

namespace CorporateMessageSystem.Tests;

public class CorporateMessageSystemTests
{
    [Fact]
    public void CorporateMessageSystemTest_Should_ReturnFalse_When_UserDidNotReadMessage()
    {
        // Act
        var user = new User();
        var message = new Message("HI", "Hello", 3);
        var userMessage = new UserMessage(message);

        // Arrange
        user.ReceiveMessage(userMessage);

        // Assert
        Assert.False(userMessage.MessageStatus);
    }

    [Fact]
    public void CorporateMessageSystemTest_Should_ReturnTrue_When_UserReadMessage()
    {
        // Act
        var user = new User();
        var message = new Message("HI", "Hello", 3);
        var userMessage = new UserMessage(message);

        // Arrange
        user.ReceiveMessage(userMessage);
        userMessage.MarkAsRead();

        // Assert
        Assert.True(userMessage.MessageStatus);
    }

    [Fact]
    public void CorporateMessageSystemTest_Should_StatusFailure_When_UserReadMessageAgain()
    {
        // Act
        var user = new User();
        var message = new Message("HI", "Hello", 3);
        var userMessage = new UserMessage(message);

        // Arrange
        user.ReceiveMessage(userMessage);
        userMessage.MarkAsRead();

        // Assert
        Assert.IsType<MarkAsReadResult.Failure>(userMessage.MarkAsRead());
    }

    [Fact]
    public void CorporateMessageSystemTest_Should_DidNotReachUser_When_MessageHasLowImportanceCriteria()
    {
        // Act
        IAddressee addressee = Substitute.For<IAddressee>();
        var filterAddressee = new FilterAddressee(addressee, 4);
        var message = new Message("Hi", "hi", 3);

        // Arrange
        filterAddressee.SendMessage(message);

        // Assert
        addressee.DidNotReceive().SendMessage(Arg.Any<Message>());
    }

    [Fact]
    public void CorporateMessageSystemTest_Should_Received_When_LogIsWrittenWhenAddresseeLoggingIsConfigured()
    {
        // Act
        ILogger logger = Substitute.For<ILogger>();
        IAddressee addressee = Substitute.For<IAddressee>();
        var loggerAddressee = new LoggingAddressee(addressee, logger);
        var message = new Message("Hi", "hi", 3);

        // Arrange
        loggerAddressee.SendMessage(message);

        // Assert
        logger.Received().Log(Arg.Any<string>());
    }

    [Fact]
    public void CorporateMessageSystemTest_Should_Received_When_SavingMessageInAFormattingArchiver()
    {
        // Act
        IFormatter formatter = Substitute.For<IFormatter>();
        var addressee = new FormattingArchiver(formatter);
        var message = new Message("Hi", "hi", 3);

        // Arrange
        addressee.Archive(message);

        // Assert
        formatter.Received().WriteHeader("Hi");
        formatter.Received().WriteBody("hi");
    }

    [Fact]
    public void
        CorporateMessageSystemTest_Should_GetValueOnce_When_ThereAreTwoAddresseesAndOneOfWhomHasAnImportanceFilterSetAndMessageWithLowerPriority()
    {
        // Act
        var user = new User();
        var firstUserAddressee = new UserAddressee(user);
        var secondUserAddressee = new UserAddressee(user);
        var filterAddressee = new FilterAddressee(firstUserAddressee, 5);
        var topic = new Topic("topic", new List<IAddressee>
        {
            filterAddressee,
            secondUserAddressee,
        });
        var message = new Message("HI", "Hello", 3);

        // Arrange
        topic.SendMessage(message);

        // Assert
        Assert.Single(user.UserMessages);
    }
}

