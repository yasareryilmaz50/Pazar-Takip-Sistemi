using System.Collections.Generic;
using SDLC_Pazar_Takip_Sistemi.DataAccess;
using SDLC_Pazar_Takip_Sistemi.Entities;

namespace SDLC_Pazar_Takip_Sistemi.Business;

public class AuditLogService
{
	private readonly AuditLogRepository _repo = new AuditLogRepository();

	public List<AuditLog> SonKayitlar(int adet = 50)
	{
		return _repo.SonKayitlariGetir(adet);
	}
}
