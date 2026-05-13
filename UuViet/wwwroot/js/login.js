// Khi trang tải, kiểm tra xem user đã đăng nhập chưa
window.onload = function () {
    const user = JSON.parse(localStorage.getItem("user"));
    if (user) {
        showUserIcon(user);
    }
};

// Mở popup login
function openLoginPopup() {
    const popup = document.createElement("div");
    popup.id = "login-popup";
    popup.style = "position: fixed; top: 0; left: 0; width: 100vw; height: 100vh; background: rgba(0, 0, 0, 0.5); display: flex; justify-content: center; align-items: center; z-index: 1000;";
    popup.innerHTML = `
        <div id="popup-container" style="background: white; padding: 40px; box-shadow: 0 6px 20px rgba(0,0,0,0.2);
                    border-radius: 12px; width: 360px; text-align: center; font-family: Arial, sans-serif;
                    color: black; position: relative; cursor: move;">
            <button onclick="closePopup()" style="position: absolute; top: 10px; right: 10px; background: transparent;
                    color: black; border: none; font-size: 18px; cursor: pointer;">&times;</button>
            <h2 style="margin-bottom: 20px; font-size: 32px; font-weight: bold;">Login</h2>
            <input type="text" id="username" placeholder="Email" style="width: 85%; padding: 12px; margin-bottom: 10px;
                   border: none; border-bottom: 2px solid black; background: transparent; color: black;
                   font-size: 16px; outline: none;"/><br>
            <input type="password" id="password" placeholder="Password" style="width: 85%; padding: 12px;
                   margin-bottom: 20px; border: none; border-bottom: 2px solid black; background: transparent;
                   color: black; font-size: 16px; outline: none;"/><br>
            <button onclick="login()" style="background: linear-gradient(135deg, #3498db, #8e44ad); color: white;
                   border: none; padding: 14px 20px; border-radius: 8px; cursor: pointer;
                   font-size: 16px; width: 100%;">Login</button>
            <p style="margin-top: 10px;"><a href="#" onclick="forgotPassword()" style="color: #3498db; text-decoration: none;">Forgot Password?</a></p>
            <p>Don't have an account? <a href="#" onclick="openRegisterPopup()" style="color: #3498db; text-decoration: none;">Sign up</a></p>
        </div>
    `;
    document.body.appendChild(popup);
}

// Mở popup đăng ký
function openRegisterPopup() {
    alert("Chức năng đăng ký sẽ được phát triển sau.");
}

// Xử lý quên mật khẩu
function forgotPassword() {
    alert("Vui lòng liên hệ quản trị viên để đặt lại mật khẩu.");
}

// Đóng popup
function closePopup() {
    document.getElementById("login-popup").remove();
}

// Xử lý đăng nhập
function login() {
    const username = document.getElementById("username").value;
    const password = document.getElementById("password").value;

    if (username && password) {
        const user = { username };
        localStorage.setItem("user", JSON.stringify(user));
        closePopup();
        showUserIcon(user);
    } else {
        alert("Please enter username and password!");
    }
}

// Hiển thị icon user
function showUserIcon(user) {
    let userIcon = document.getElementById("user-icon");
    if (!userIcon) {
        userIcon = document.createElement("div");
        userIcon.id = "user-icon";
        userIcon.style = "position: fixed; top: 10px; right: 10px; width: 40px; height: 40px;background: rgba(0, 0, 0, 0.5); color: white; display: flex; justify - content: center; align - items: center; border - radius: 50 %; font - size: 18px; cursor: pointer; font - family: Arial, sans - serif; ";
        userIcon.innerHTML = "👤";
        userIcon.onclick = toggleUserInfo;
        document.body.appendChild(userIcon);
    }
}

// Hiển thị thông tin user khi nhấn vào icon
function toggleUserInfo() {
    let userInfo = document.getElementById("user-info");
    if (userInfo) {
        userInfo.remove();
        return;
    }
    const user = JSON.parse(localStorage.getItem("user"));
    if (user) {
        userInfo = document.createElement("div");
        userInfo.id = "user-info";
        userInfo.style = "position: fixed; top: 50px; right: 10px; background: white; color: black; padding: 12px 18px; border-radius: 10px; font-size: 16px; box-shadow: 0 4px 8px rgba(0,0,0,0.2); font-family: Arial, sans-serif;";
        userInfo.innerHTML = `Welcome, ${user.username} <br><button onclick="logout()" style="background: #dc3545; color: white; border: none; padding: 8px 14px; border-radius: 6px; cursor: pointer; font-size: 14px;">Logout</button>`;
        document.body.appendChild(userInfo);
    }
}

// Đăng xuất
function logout() {
    localStorage.removeItem("user");
    document.getElementById("user-icon").remove();
    const userInfo = document.getElementById("user-info");
    if (userInfo) userInfo.remove();
}