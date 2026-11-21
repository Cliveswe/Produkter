using System;
using System.Collections.Generic;
using System.Text;

namespace Produkter.Shared.Dto;

public record NewBestallningDto
{
    public int KundId { get; set; }
    public List<NewBestallningsradDto> Bestallningsrader { get; set; } = new List<NewBestallningsradDto>();
}
