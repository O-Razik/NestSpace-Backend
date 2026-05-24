namespace EventScheduleService.ABS.IHelpers;

public interface IMapper<TSource, TDto>
{
    TDto ToDto(TSource source);
    
    TSource ToEntity(TDto dto);
}

public interface IEntityMapper<out TSource, in TDto>
{
    TSource ToEntity(TDto dto);
}
