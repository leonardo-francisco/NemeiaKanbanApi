using AutoMapper;
using Nemeia.Kanban.Application.Boards.DTOs;
using Nemeia.Kanban.Application.Cards.DTOs;
using Nemeia.Kanban.Application.Columns.DTOs;
using Nemeia.Kanban.Application.Users.DTOs;
using Nemeia.Kanban.Domain.Boards.Entities;
using Nemeia.Kanban.Domain.Cards.Entities;
using Nemeia.Kanban.Domain.Columns.Entities;
using Nemeia.Kanban.Domain.Users.Entities;

namespace Nemeia.Kanban.Application.Common.Mappings
{
    public sealed class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<User, UserDto>();

            CreateMap<KanbanCard, KanbanCardDto>();

            CreateMap<KanbanColumn, KanbanColumnDto>()
                .ForMember(
                    destination => destination.Cards,
                    options => options.MapFrom(
                        source => source.Cards
                            .OrderBy(card => card.Position)));

            CreateMap<Board, BoardDto>()
                .ForMember(
                    destination => destination.Columns,
                    options => options.MapFrom(
                        source => source.Columns
                            .OrderBy(column => column.Position)));
        }
    }
}
