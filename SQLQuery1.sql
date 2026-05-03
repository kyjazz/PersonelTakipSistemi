Select  p.PesonelID,p.Adi,p.Soyadi,p.Telefon,p.Adres,p.Email,d.Departman,p.Durumu,p.Maasi,p.GirisTarihi,p.Aciklama 
From Personeller p , Departmanlar d where p.DepartmanID=d.DepartmanID
