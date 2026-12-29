namespace Smart.Results;

public sealed class ErrorTests
{
    //--------------------------------------------------------------------------------
    // Error
    //--------------------------------------------------------------------------------

    [Fact]
    public void MessageIsStored()
    {
        // Arrange
        var error = new Error("test");

        // Act & Assert
        Assert.Equal("test", error.Message);
    }

    [Fact]
    public void ToStringReturnsMessage()
    {
        // Arrange
        var error = new Error("test");

        // Act & Assert
        Assert.Equal("test", error.ToString());
    }

    [Fact]
    public void ToStringOfDerivedErrorReturnsMessage()
    {
        // Arrange
        var error = new NotFoundError(5);

        // Act & Assert
        Assert.Equal(5, error.Id);
        Assert.Equal("User is not found.", error.ToString());
        Assert.Equal("oops", new ExceptionError(new InvalidOperationException("oops")).ToString());
        Assert.Equal("error1", new AggregateError([new Error("error1"), new Error("error2")]).ToString());
    }

    [Fact]
    public void EqualityIsByValue()
    {
        // Act & Assert
        Assert.Equal(new Error("test"), new Error("test"));
        Assert.NotEqual(new Error("test"), new Error("other"));
    }

    [Fact]
    public void ImplicitConversionFromString()
    {
        // Act
        Error error = "test";

        // Assert
        Assert.Equal("test", error.Message);
    }

    [Fact]
    public void ImplicitConversionFromException()
    {
        // Arrange
        var exception = new InvalidOperationException("oops");

        // Act
        Error error = exception;

        // Assert
        var exceptionError = Assert.IsType<ExceptionError>(error);
        Assert.Same(exception, exceptionError.Exception);
        Assert.Equal("oops", exceptionError.Message);
    }

    //--------------------------------------------------------------------------------
    // AggregateError
    //--------------------------------------------------------------------------------

    [Fact]
    public void AggregateErrorHoldsErrors()
    {
        // Arrange
        var error1 = new Error("error1");
        var error2 = new Error("error2");

        // Act
        var aggregateError = new AggregateError([error1, error2]);

        // Assert
        Assert.Equal(2, aggregateError.Errors.Count);
        Assert.Same(error1, aggregateError.Errors[0]);
        Assert.Same(error2, aggregateError.Errors[1]);
        Assert.Equal("error1", aggregateError.Message);
    }

    [Fact]
    public void AggregateErrorMessageIsDefaultWhenEmpty()
    {
        // Act
        var aggregateError = new AggregateError([]);

        // Assert
        Assert.Equal("Error.", aggregateError.Message);
    }

    [Fact]
    public void AggregateErrorCopiesSourceList()
    {
        // Arrange
        var error1 = new Error("error1");
        var list = new List<Error> { error1 };

        // Act
        var aggregateError = new AggregateError(list);
        list.Add(new Error("error2"));
        list[0] = new Error("changed");

        // Assert
        Assert.Single(aggregateError.Errors);
        Assert.Same(error1, aggregateError.Errors[0]);
        Assert.Equal("error1", aggregateError.Message);
    }

    [Fact]
    public void AggregateErrorEqualityIsByErrors()
    {
        // Arrange
        var aggregateError = new AggregateError([new Error("error1"), new NotFoundError(2)]);
        var same = new AggregateError([new Error("error1"), new NotFoundError(2)]);

        // Act & Assert
        Assert.True(aggregateError.Equals(same));
        Assert.Equal(aggregateError.GetHashCode(), same.GetHashCode());
        Assert.False(aggregateError.Equals(new AggregateError([new Error("error1"), new NotFoundError(3)])));
        Assert.False(aggregateError.Equals(new AggregateError([new Error("error1")])));
        Assert.False(new AggregateError([new Error("error1"), new Error("error2"), new Error("error3")]).Equals(new AggregateError([new Error("error1"), new Error("error3"), new Error("error2")])));
        Assert.False(aggregateError.Equals(aggregateError with { Message = "other" }));
    }

    private sealed record NotFoundError(int Id) : Error("User is not found.");
}
