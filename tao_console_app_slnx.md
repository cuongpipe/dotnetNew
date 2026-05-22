### tạo thêm page
dotnet new page -n About -o Pages
Giải thích:
 -n About: Đặt tên trang là About.
 -o Pages: Đặt file vào thư mục Pages
 

dotnet new page -n Index -o Pages/Students/





dotnet new page -n About -o Pages
### lệnh tạo razer page:
dotnet new webapp -o name





rm -rf .git

git init
echo ".codespaces/" >> .gitignore
git add .
git commit -m "init clean"
git branch -M main
git remote add origin https://github.com/longliora/dotnet
git push -u origin main --force