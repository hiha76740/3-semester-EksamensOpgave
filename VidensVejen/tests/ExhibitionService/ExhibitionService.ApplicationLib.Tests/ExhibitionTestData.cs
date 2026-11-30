//using ExhibitionService.DomainLib.Entities.Exhibitions;
//using ExhibitionService.DomainLib.ValueObjects.Exhibitions;
//using ExhibitionService.DomainLib.ValueObjects.ServiceIds;
//using ExhibitionService.FacadeLib.Commands.DTOs.Drafts;
//using ExhibitionService.FacadeLib.Commands.DTOs.Exhibitions;

//namespace ExhibitionService.ApplicationLib.Tests;

//internal static class ExhibitionTestData
//{
//    internal static Exhibition Published()
//    {
//        return Exhibition.Create(
//            new ExhibitionId(Guid.NewGuid()),
//            "Old",
//            "Old EN",
//            new ImageId(Guid.NewGuid()
//            ),
//            [
//                new NewSubject(
//                    "Quiz",
//                    "Quiz EN",
//                    "quiz",
//                    "Description",
//                    "Description EN",
//                    Guid.NewGuid(),
//                    []
//                )
//            ]
//        );
//    }

//    internal static PublishExhibitionCommand Publication(Guid id)
//    {
//        return new PublishExhibitionCommand(
//            id,
//            "New",
//            "New EN",
//            Guid.NewGuid(),
//            [
//                new PublishSubjectCommand(
//                    "Quiz",
//                    "Quiz EN",
//                    "quiz",
//                    "Description",
//                    "Description EN",
//                    Guid.NewGuid(),
//                    []
//                )
//            ],
//            []
//        );
//    }

//    internal static UpdateExhibitionDraftCommand DraftContent(Guid id)
//    {
//        return new UpdateExhibitionDraftCommand(
//            id,
//            "Draft",
//            "Draft EN",
//            Guid.NewGuid(),
//            [
//                new UpdateSubjectDraftCommand(
//                    Guid.NewGuid(),
//                    "Quiz",
//                    "Quiz EN",
//                    "quiz",
//                    "Description",
//                    "Description EN",
//                    Guid.NewGuid(),
//                    Guid.NewGuid(),
//                    true,
//                    [
//                        new UpdateTopicDraftCommand(
//                            "Topic",
//                            "Topic EN",
//                            "Description",
//                            "Description EN",
//                            "Body",
//                            "Body EN",
//                            "Label",
//                            "Label EN",
//                            "Text",
//                            "Text EN",
//                            "Quote",
//                            "Quote EN"
//                        )
//                    ]
//                )
//            ],
//            [1, 2, 3]
//        );
//    }
//}
