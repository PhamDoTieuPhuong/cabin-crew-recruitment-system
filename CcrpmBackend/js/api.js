const API_BASE_URL = "http://localhost:5148/api"; // Kiểm tra port trong launchSettings.json của bạn

// Hàm helper để gọi API
const apiClient = {
    get: async (endpoint) => request(endpoint, 'GET'),
    post: async (endpoint, body) => request(endpoint, 'POST', body),
    put: async (endpoint, body) => request(endpoint, 'PUT', body),
    delete: async (endpoint) => request(endpoint, 'DELETE')
};

async function request(endpoint, method, body = null) {
    const token = localStorage.getItem("jwtToken");
    
    const headers = {
        'Content-Type': 'application/json'
    };

    if (token) {
        headers['Authorization'] = `Bearer ${token}`;
    }

    const config = {
        method: method,
        headers: headers,
    };

    if (body) {
        config.body = JSON.stringify(body);
    }

    try {
        const response = await fetch(`${API_BASE_URL}${endpoint}`, config);
        
        // Xử lý lỗi 401 (Hết hạn token hoặc chưa đăng nhập)
        if (response.status === 401) {
            alert("Phiên đăng nhập hết hạn. Vui lòng đăng nhập lại.");
            localStorage.removeItem("jwtToken");
            localStorage.removeItem("userRole");
            window.location.href = "/login.html"; // Đường dẫn file login của bạn
            return;
        }

        const data = await response.json();
        
        if (!response.ok) {
            throw new Error(data.Message || "Có lỗi xảy ra");
        }

        return data;
    } catch (error) {
        console.error("API Error:", error);
        throw error;
    }
}

// Hàm này sẽ tự động chạy khi trang web tải xong
document.addEventListener("DOMContentLoaded", () => {
    updateNotificationBadge();
});

async function updateNotificationBadge() {
    const token = localStorage.getItem('jwtToken');
    if (!token) return; // Chưa đăng nhập thì thôi

    const badge = document.querySelector('.icon-button .badge'); 
    // Lưu ý: Class .badge phải khớp với HTML của bạn (ví dụ trong top-navbar)

    if (badge) {
        try {
            // Gọi API lấy số lượng chưa đọc
            // Đảm bảo API_BASE_URL đã được định nghĩa hoặc thay cứng http://localhost:5148/api
            const API_URL = (typeof API_BASE_URL !== 'undefined' ? API_BASE_URL : 'http://localhost:5148/api');
            
            const res = await fetch(`${API_URL}/Notification/unread-count`, {
                headers: { 'Authorization': `Bearer ${token}` }
            });

            if (res.ok) {
                const data = await res.json();
                if (data.count > 0) {
                    badge.style.display = 'flex'; // Hoặc 'block'
                    badge.textContent = data.count > 99 ? '99+' : data.count;
                } else {
                    badge.style.display = 'none'; // Ẩn nếu không có thông báo
                }
            }
        } catch (e) {
            console.error("Lỗi tải thông báo:", e);
        }
    }
}

// Hàm logout dùng chung
function logout() {
    localStorage.clear();
    window.location.href = "/login.html";
}