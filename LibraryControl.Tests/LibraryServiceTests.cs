using LibraryControl.Core;
using Moq;
using NUnit.Framework;

namespace LibraryControl.Tests;

[TestFixture]
public class LibraryServiceTests
{
    // Примерен тест. НЕ го изтривайте.
    [Test]
    public void CanBorrow_ZeroBooks_ReturnsTrue()
    {
        var rateMock = new Mock<IDailyRateService>();
        var library = new LibraryService(rateMock.Object);

        bool result = library.CanBorrow(0);

        Assert.That(result, Is.True);
    }

    private LibraryService _libraryService;

    [SetUp]
    public void Setup()
    {
        _libraryService = new LibraryService(new FakeRateService());
    }

    [TestCase(4, true)]
    [TestCase(5, false)]
    [TestCase(6, false)]

    public void CanBorrow_ShouldReturnExpectedResult(
        int currentLoans, bool expectedResult)
    {
        
        bool result = _libraryService.CanBorrow(currentLoans);

        Assert.That(result, Is.EqualTo(expectedResult));
    }


    [TestCase(-1)]
   
    public void CanBorrow_ShouldThrowException_WhenCurrentLoansIsNegative(
        int currentLoans)
    {
        
        Assert.Throws<ArgumentOutOfRangeException>(
            () => _libraryService.CanBorrow(currentLoans));
    }
    // Добавете тестовете от заданията:
    // 1. [TestCase] при 4, 5 и 6 заети книги.
    // 2. Assert.Throws при -1 заети книги.
    // 3. Setup / Returns: дневна ставка 0.50m за "STUDENT".
    // 4. Verify / Times.Once за валидно закъснение.
    // 5. Verify / Times.Never и It.IsAny<string>() при 0 дни.
}

public class FakeRateService : IDailyRateService
{
    public decimal GetDailyRate(string readerType)
    {
        return 1m;
    }
}
