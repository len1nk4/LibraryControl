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
    private Mock<IDailyRateService> _rateServiceMock;

    [SetUp]
    public void Setup()
    {
        _rateServiceMock = new Mock<IDailyRateService>();

        _rateServiceMock
            .Setup(x => x.GetDailyRate("STUDENT"))
            .Returns(0.50m);

        _libraryService = new LibraryService(_rateServiceMock.Object);
    }

    [TestCase(4, true)]
    [TestCase(5, false)]
    [TestCase(6, false)]

    public void CanBorrow_ShouldReturnExpectedResult(
        int currentLoans, bool expectedResult)
    {
        var library = new LibraryService(null);

        bool result = library.CanBorrow(currentLoans);

        Assert.That(result, Is.EqualTo(expectedResult));
    }

    [TestCase(-1)]
    public void CanBorrow_ShouldThrowException_WhenCurrentLoansIsNegative(
        int currentLoans)
    {
        var library = new LibraryService(null);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => library.CanBorrow(currentLoans));
    }

    [Test]
    public void CalculateFine_ShouldReturn2_When4DaysLate()
    {
                decimal result = _libraryService.CalculateFine(4, "STUDENT");


        Assert.That(result, Is.EqualTo(2m));

       _rateServiceMock.Verify(
         x => x.GetDailyRate("STUDENT"),
         Times.Once());
    }

    [Test]

    public void CalculateFine_ShouldReturn0_When0DaysLate()
    {
        decimal result = _libraryService.CalculateFine(0, "STUDENT");

        Assert.That(result, Is.EqualTo(0m));

        _rateServiceMock.Verify(
            x => x.GetDailyRate(It.IsAny<string>()), Times.Never());
    }

    // Добавете тестовете от заданията:
    // 1. [TestCase] при 4, 5 и 6 заети книги.
    // 2. Assert.Throws при -1 заети книги.
    // 3. Setup / Returns: дневна ставка 0.50m за "STUDENT".
    // 4. Verify / Times.Once за валидно закъснение.
    // 5. Verify / Times.Never и It.IsAny<string>() при 0 дни.
}
