import request from './request'

class ChunkUploader {
    constructor(file, chunkSize = 2 * 1024 * 1024) {
        this.file = file;
        this.chunkSize = chunkSize;
        this.totalChunks = Math.ceil(file.size / chunkSize);
        this.fileId = this.generateFileId();
        this.uploadedChunks = 0;
    }

    generateFileId() {
        return `${Date.now()}-${Math.random().toString(36).substr(2, 9)}`;
    }

    async uploadChunk(chunk, chunkNumber) {
        const formData = new FormData();
        const chunkFile = new File([chunk], 'chunk', { type: this.file.type });
        formData.append('chunk', chunkFile);
        formData.append('fileId', this.fileId);
        formData.append('chunkNumber', chunkNumber.toString());
        formData.append('totalChunks', this.totalChunks.toString());
        formData.append('chunkSize', this.chunkSize.toString());
        formData.append('totalSize', this.file.size.toString());
        formData.append('fileName', this.file.name);

        try {
            const response = await request({
                url: '/api/Video/chunk-upload',
                method: 'POST',
                data: formData,
                headers: {
                    'Content-Type': 'multipart/form-data'
                },
                transformRequest: [(data) => data],
                processData: false,
                mimeType: 'multipart/form-data'
            });
            return response.data;
        } catch (error) {
            console.error('上传分片失败:', error);
            throw error;
        }
    }

    async start(onProgress) {
        let videoUrl;
        for (let i = 0; i < this.totalChunks; i++) {
            const start = i * this.chunkSize;
            const end = Math.min(start + this.chunkSize, this.file.size);
            const chunk = this.file.slice(start, end);

            const response = await this.uploadChunk(chunk, i + 1);
            if (i === this.totalChunks - 1) {
                videoUrl = response;
            }


            this.uploadedChunks++;
            if (onProgress) {
                const progress = (this.uploadedChunks / this.totalChunks) * 100;
                onProgress(progress);
            }
        }

        return videoUrl;
    }
}

export default ChunkUploader; 