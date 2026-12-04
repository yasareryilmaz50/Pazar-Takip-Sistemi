using System.Collections.Generic;
using SDLC_Pazar_Takip_Sistemi.DataAccess;
using SDLC_Pazar_Takip_Sistemi.Entities;

namespace SDLC_Pazar_Takip_Sistemi.Business;

public class DepoService
{
	private readonly DepoRepository _repo = new DepoRepository();

	public List<Depo> Listele()
	{
		return _repo.TumunuGetir();
	}

	public List<DashboardVeri> DolulukAnalizi()
	{
		return _repo.DolulukAnaliziGetir();
	}
}
