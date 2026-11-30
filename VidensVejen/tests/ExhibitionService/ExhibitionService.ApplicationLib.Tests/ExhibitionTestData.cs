using ExhibitionService.DomainLib.Entities.Exhibitions;
using ExhibitionService.DomainLib.ValueObjects.Exhibitions;
using ExhibitionService.DomainLib.ValueObjects.ServiceIds;
using ExhibitionService.FacadeLib.Commands.DTOs.Drafts;
using ExhibitionService.FacadeLib.Commands.DTOs.Exhibitions;

namespace ExhibitionService.ApplicationLib.Tests;

internal static class ExhibitionTestData
{
    internal static Exhibition Published()
    {
        return Exhibition.Create(new ExhibitionId(Guid.NewGuid()), "Old", "Old EN", new ExhibitionTheme(new ImageId(Guid.NewGuid()
            ), new ImageId(Guid.NewGuid()), "system"), [
                new NewSubject("Quiz", "Quiz EN", "quiz", "Description", "Description EN", Guid.NewGuid(), new SubjectTheme("#123456", "#FFFFFF"), [])
            ]);
    }

    internal static PublishExhibitionCommand Publication(Guid id)
    {
        return new PublishExhibitionCommand(id, "New", "New EN", Guid.NewGuid(), Guid.NewGuid(), "system", [
                new PublishSubjectCommand("Quiz", "Quiz EN", "quiz", "Description", "Description EN", Guid.NewGuid(), "#123456", "#FFFFFF", [])
            ], []);
    }

    internal static UpdateExhibitionDraftCommand DraftContent(Guid id)
    {
        return new UpdateExhibitionDraftCommand(id, "Draft", "Draft EN", Guid.NewGuid(), Guid.NewGuid(), "system", [
                new UpdateSubjectDraftCommand(Guid.NewGuid(), "Quiz", "Quiz EN", "quiz", "Description",
                     "Description EN", Guid.NewGuid(), Guid.NewGuid(), true, "#123456", "#FFFFFF", [
                        new UpdateTopicDraftCommand("Topic", "Topic EN", "Description", "Description EN",
                             "Body", "Body EN", "Label", "Label EN", "Text", "Text EN", "Quote", "Quote EN",
                             "#123456", "#FFFFFF")
                    ])
            ], [1, 2, 3]);
    }
}
