dotnet run --project DoAnTotNghiep.csproj
dotnet build DoAnDemo-master.sln

dotnet ef migrations add InitialCreate
dotnet ef database update

Tác vụ	Lệnh
Xem log web app	docker logs kbhome_webapp -f
Xem log SQL Server	docker logs doankbhome-final-sqlserver-1 -f
Dừng toàn bộ hệ thống	docker compose down
Khởi động lại	docker compose up -d
Rebuild khi chỉnh code	docker compose up -d --build

dotnet ef database drop
dotnet ef database update