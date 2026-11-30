namespace VidensVejen.Kiosk.Web.Tests;

internal static class KioskTestData
{
    internal static TopicResponse Topic()
    {
        return new(
        "Genbrug", "Recycling", "Beskrivelse", "Description", "Brødtekst", "Body",
        "Prøv selv", "Try it", "Tip", "Advice", "Citat", "Quote", "#123456", "#FFFFFF");
    }

    internal static SubjectResponse Subject()
    {
        return new(
        Guid.NewGuid(), "affald", "Affald", "Waste", "Om affald", "About waste",
        null, "#654321", "#ABCDEF", [Topic()]);
    }

    internal static ExhibitionResponse Exhibition()
    {
        return new(
        Guid.NewGuid(), "Affaldsbyen", "Waste city", Guid.NewGuid(), Guid.NewGuid(),
        "Georgia", [Subject()], [1]);
    }

    internal static QuizResponse Quiz(Guid exhibitionId)
    {
        return new(
        Guid.NewGuid(), "Affaldsquiz", "Waste quiz", exhibitionId, "Vertikalt",
        "Flot klaret", "Well done", [new QuestionResponse(Guid.NewGuid(), "Hvor?", "Where?",
            [new ChoiceResponse("Glas", "Glass", true, "Ja", "Yes"),
             new ChoiceResponse("Papir", "Paper", false, "Nej", "No")])],
        "Vælg svar", "Choose answer", [1]);
    }

    internal static StartSessionResponse Session(QuizResponse quiz)
    {
        return new(Guid.NewGuid(),
        new PlayQuizResponse(quiz.Id, quiz.Title, quiz.TitleEn, quiz.QuizLayout,
            quiz.EndMessage, quiz.EndMessageEn,
            quiz.Questions.Select(q => new PlayQuestionResponse(q.Id, q.Text, q.TextEn,
                q.Choices.Select((c, i) => new PlayChoiceResponse(i, c.Text, c.TextEn)).ToList())).ToList()));
    }
}
