using AlQuran.SDK.Exceptions;

namespace AlQuran.SDK.Tests;

public class ExceptionTests
{
    #region SurahNotFoundException

    [Fact]
    public void SurahNotFoundException_DefaultConstructor_Should_HaveDefaultMessage()
    {
        var ex = new SurahNotFoundException();
        Assert.NotNull(ex.Message);
    }

    [Fact]
    public void SurahNotFoundException_WithMessage_Should_HaveCorrectMessage()
    {
        var ex = new SurahNotFoundException("test message");
        Assert.Equal("test message", ex.Message);
    }

    [Fact]
    public void SurahNotFoundException_WithInnerException_Should_HaveCorrectInner()
    {
        var inner = new InvalidOperationException("inner");
        var ex = new SurahNotFoundException("outer", inner);
        Assert.Same(inner, ex.InnerException);
    }

    #endregion

    #region AyahNotFoundException

    [Fact]
    public void AyahNotFoundException_DefaultConstructor_Should_HaveDefaultMessage()
    {
        var ex = new AyahNotFoundException();
        Assert.NotNull(ex.Message);
    }

    [Fact]
    public void AyahNotFoundException_WithMessage_Should_HaveCorrectMessage()
    {
        var ex = new AyahNotFoundException("test message");
        Assert.Equal("test message", ex.Message);
    }

    [Fact]
    public void AyahNotFoundException_WithInnerException_Should_HaveCorrectInner()
    {
        var inner = new InvalidOperationException("inner");
        var ex = new AyahNotFoundException("outer", inner);
        Assert.Same(inner, ex.InnerException);
    }

    #endregion

    #region JuzNotFoundException

    [Fact]
    public void JuzNotFoundException_DefaultConstructor_Should_HaveDefaultMessage()
    {
        var ex = new JuzNotFoundException();
        Assert.NotNull(ex.Message);
    }

    [Fact]
    public void JuzNotFoundException_WithMessage_Should_HaveCorrectMessage()
    {
        var ex = new JuzNotFoundException("test message");
        Assert.Equal("test message", ex.Message);
    }

    [Fact]
    public void JuzNotFoundException_WithInnerException_Should_HaveCorrectInner()
    {
        var inner = new InvalidOperationException("inner");
        var ex = new JuzNotFoundException("outer", inner);
        Assert.Same(inner, ex.InnerException);
    }

    #endregion

    #region TranslationNotFoundException

    [Fact]
    public void TranslationNotFoundException_DefaultConstructor_Should_HaveDefaultMessage()
    {
        var ex = new TranslationNotFoundException();
        Assert.Equal("The specified translation was not found or is unavailable.", ex.Message);
    }

    [Fact]
    public void TranslationNotFoundException_WithMessage_Should_HaveCorrectMessage()
    {
        var ex = new TranslationNotFoundException("test message");
        Assert.Equal("test message", ex.Message);
    }

    [Fact]
    public void TranslationNotFoundException_WithInnerException_Should_HaveCorrectInner()
    {
        var inner = new InvalidOperationException("inner");
        var ex = new TranslationNotFoundException("outer", inner);
        Assert.Equal("outer", ex.Message);
        Assert.Same(inner, ex.InnerException);
    }

    #endregion

    #region Default messages

    [Fact]
    public void SurahNotFoundException_DefaultMessage_Is_Descriptive()
    {
        Assert.Equal("The specified Surah was not found.", new SurahNotFoundException().Message);
    }

    [Fact]
    public void AyahNotFoundException_DefaultMessage_Is_Descriptive()
    {
        Assert.Equal("The specified Ayah was not found.", new AyahNotFoundException().Message);
    }

    [Fact]
    public void JuzNotFoundException_DefaultMessage_Is_Descriptive()
    {
        Assert.Equal("The specified Juz was not found.", new JuzNotFoundException().Message);
    }

    #endregion

    #region Inheritance

    [Fact]
    public void All_SDK_Exceptions_Derive_From_Exception()
    {
        Assert.IsAssignableFrom<Exception>(new SurahNotFoundException());
        Assert.IsAssignableFrom<Exception>(new AyahNotFoundException());
        Assert.IsAssignableFrom<Exception>(new JuzNotFoundException());
        Assert.IsAssignableFrom<Exception>(new TranslationNotFoundException());
    }

    #endregion
}
