# Base image cho runtime
FROM mcr.microsoft.com/dotnet/aspnet:6.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

# Image cho build
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Cài đặt các công cụ cần thiết
RUN  wget https://gitlab.com/hangtran10.10.98/duringtest/-/archive/main/duringtest-main.tar.gz 
	
RUN  tar -xzvf duringtest-main.tar.gz

# Chuyển vào thư mục dự án chính
WORKDIR /src


# 🔹 Sao chép từng tệp `.csproj` vào đúng thư mục
WORKDIR /src/duringtest-main/DuringTest/DuringTest

#COPY DuringTest.csproj /src/duringtest-main/DuringTest/

# 🔹 Chạy restore để tải dependencies
#WORKDIR /src/duringtest-main/DuringTest/DuringTest/
RUN dotnet restore "/src/duringtest-main/DuringTest/DuringTest/DuringTest.csproj"

# 🔹 Sao chép toàn bộ mã nguồn vào container (quan trọng!)
#COPY . /src/

# 🏗️ Build dự án
RUN dotnet build "DuringTest.csproj" -c $BUILD_CONFIGURATION -o /app/build

# 🚀 Publish dự án
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
WORKDIR /src/duringtest-main/DuringTest/DuringTest
RUN dotnet publish "DuringTest.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# 🎯 Image cuối cùng để chạy ứng dụng
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "DuringTest.dll"]
