export const DEFAULT_CANDIDATES = [
    {
        id: 1,
        phone: "0901234567",
        source: "Facebook",
        fullName: "Nguyễn Văn A",
        email: "vana@gmail.com",
        campaign: "Tuyển Dev FE",
        position: "Frontend Developer",
        jobPost: "Dev FE React",
        round: "CV",
        rating: 4,
        applyDate: "2024-11-01",
        educationLevel: "Đại học",
        school: "ĐH Bách Khoa",
        major: "CNTT",
        lastCompany: "ABC Tech",
        profileFit: "Phù hợp",
        area: "Hà Nội",
        recruiter: "",
        receiveInfo: "Website",
        talentPool: true
    },
    {
        id: 2,
        phone: "0912345678",
        source: "LinkedIn",
        fullName: "Trần Thị B",
        email: "thib@gmail.com",
        campaign: "Tuyển QA",
        position: "QA Engineer",
        jobPost: "QA Manual",
        round: "Interview",
        rating: 3,
        applyDate: "2024-11-05",
        educationLevel: "Cao đẳng",
        school: "FPT Polytechnic",
        major: "CNTT",
        lastCompany: "XYZ Software",
        profileFit: "Cân nhắc",
        area: "HCM",
        recruiter: "Anh C",
        receiveInfo: "Facebook",
        talentPool: false
    }
];

const STORAGE_KEY = 'candidate_data';

export const candidateService = {
    // Lấy dữ liệu
    getAll() {
        const data = localStorage.getItem(STORAGE_KEY);
        if (!data) {
            // Nếu storage trống, lưu mặc định vào và trả về mặc định
            this.saveAll(DEFAULT_CANDIDATES);
            return DEFAULT_CANDIDATES;
        }
        try {
            return JSON.parse(data);
        } catch (error) {
            console.error("Lỗi đọc dữ liệu:", error);
            return DEFAULT_CANDIDATES;
        }
    },

    // Kiểm tra dữ liệu hợp lệ
    validateData(candidate){
        if(!candidate.fullName || candidate.fullName.trim() === ""){
            return { valid: false, message: "Họ và tên không được để trống." };
        }
        if(!candidate.email || candidate.email.trim() === ""){
            return { valid: false, message: "Email không được để trống." };
        }
        
        if(!candidate.applyDate || candidate.applyDate.trim() === ""){
            return { valid: false, message: "Ngày ứng tuyển không được để trống." };
        }

        return true;
    },

    saveAll(candidates) {
        localStorage.setItem(STORAGE_KEY, JSON.stringify(candidates));
    },

};