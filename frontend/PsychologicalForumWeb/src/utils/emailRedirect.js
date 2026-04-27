const emailProviders = {
    'qq.com': 'https://mail.qq.com',
    'gmail.com': 'https://mail.google.com',
    '163.com': 'https://mail.163.com',
    'outlook.com': 'https://outlook.live.com',
    'hotmail.com': 'https://outlook.live.com',
    'yahoo.com': 'https://mail.yahoo.com'
};

export const getEmailProvider = (email) => {
    const domain = email.split('@')[1];
    return emailProviders[domain] || null;
}; 