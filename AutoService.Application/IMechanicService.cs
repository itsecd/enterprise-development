using AutoService.Contracts;

namespace AutoService.Application;

/// <summary>Операции с механиками.</summary>
public interface IMechanicService : ICrudService<MechanicInput, MechanicInput, MechanicResponse>
{
}
