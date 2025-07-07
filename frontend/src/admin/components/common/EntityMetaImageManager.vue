<template>
  <div class="entity-meta-image-manager">
    <div class="meta-image-header">
      <h6 class="mb-2">
        <i class="fas fa-share-alt me-2"></i>
        Мета-зображення для соціальних мереж
      </h6>
      <p class="text-muted small mb-3">
        Це зображення буде відображатися при поширенні посилання в соціальних мережах.
        Рекомендований розмір: 1200x630 пікселів.
      </p>
    </div>

    <div class="meta-image-container">
      <!-- Поточне мета-зображення -->
      <div v-if="currentImageUrl" class="current-meta-image">
        <div class="meta-image-preview">
          <img 
            :src="currentImageUrl" 
            :alt="imageAlt"
            class="meta-image"
            @click="openImageViewer"
          />
          <div class="meta-image-overlay">
            <button 
              type="button"
              class="btn btn-sm btn-danger"
              @click="removeImage"
              :disabled="uploading"
              title="Видалити мета-зображення"
            >
              <i class="fas fa-trash"></i>
            </button>
            <button 
              type="button"
              class="btn btn-sm btn-primary"
              @click="openImageViewer"
              title="Переглянути в повному розмірі"
            >
              <i class="fas fa-eye"></i>
            </button>
          </div>
        </div>
        
        <!-- Превью соціальної картки -->
        <div class="social-preview mt-3">
          <div class="social-card">
            <img :src="currentImageUrl" class="social-card-image" />
            <div class="social-card-content">
              <h6 class="social-card-title">{{ socialPreviewTitle }}</h6>
              <p class="social-card-description">{{ socialPreviewDescription }}</p>
              <small class="social-card-url">{{ socialPreviewUrl }}</small>
            </div>
          </div>
        </div>
      </div>

      <!-- Зона завантаження -->
      <div 
        v-else
        class="meta-upload-zone"
        :class="{ 'drag-over': isDragOver }"
        @drop="handleDrop"
        @dragover.prevent="isDragOver = true"
        @dragleave="isDragOver = false"
        @click="triggerFileInput"
      >
        <div class="upload-content">
          <i class="fab fa-facebook-f upload-icon"></i>
          <i class="fab fa-twitter upload-icon"></i>
          <i class="fab fa-linkedin-in upload-icon"></i>
          <p class="upload-text">
            Додати мета-зображення для соціальних мереж
          </p>
          <p class="upload-hint">
            Рекомендований розмір: 1200x630px<br>
            {{ uploadHint }}
          </p>
        </div>
      </div>

      <!-- Прогрес завантаження -->
      <div v-if="uploading" class="upload-progress">
        <div class="progress">
          <div 
            class="progress-bar bg-info" 
            :style="{ width: uploadProgress + '%' }"
          ></div>
        </div>
        <p class="progress-text">Завантаження мета-зображення: {{ uploadProgress }}%</p>
      </div>

      <!-- Помилки -->
      <div v-if="error" class="alert alert-danger mt-2">
        {{ error }}
      </div>
    </div>

    <!-- Прихований input для файлів -->
    <input
      ref="fileInput"
      type="file"
      accept="image/*"
      style="display: none"
      @change="handleFileSelect"
    />

    <!-- Модальне вікно для перегляду зображення -->
    <div 
      v-if="showImageViewer" 
      class="modal fade show d-block"
      @click="closeImageViewer"
    >
      <div class="modal-dialog modal-lg" @click.stop>
        <div class="modal-content">
          <div class="modal-header">
            <h5 class="modal-title">{{ imageAlt }}</h5>
            <button 
              type="button" 
              class="btn-close"
              @click="closeImageViewer"
            ></button>
          </div>
          <div class="modal-body text-center">
            <img 
              :src="currentImageUrl" 
              :alt="imageAlt"
              class="img-fluid"
            />
            <div class="mt-3">
              <h6>Превью в соціальних мережах:</h6>
              <div class="social-card mx-auto" style="max-width: 500px;">
                <img :src="currentImageUrl" class="social-card-image" />
                <div class="social-card-content">
                  <h6 class="social-card-title">{{ socialPreviewTitle }}</h6>
                  <p class="social-card-description">{{ socialPreviewDescription }}</p>
                  <small class="social-card-url">{{ socialPreviewUrl }}</small>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import imageService from '@/services/image.service';

export default {
  name: 'EntityMetaImageManager',
  props: {
    entityType: {
      type: String,
      required: true,
      validator: (value) => ['product', 'category', 'company'].includes(value)
    },
    entityId: {
      type: String,
      default: null
    },
    currentImage: {
      type: String,
      default: null
    },
    imageAlt: {
      type: String,
      default: 'Мета-зображення'
    },
    socialPreviewTitle: {
      type: String,
      default: 'Заголовок сторінки'
    },
    socialPreviewDescription: {
      type: String,
      default: 'Опис сторінки для соціальних мереж'
    },
    socialPreviewUrl: {
      type: String,
      default: 'https://example.com'
    },
    maxSize: {
      type: Number,
      default: 5 * 1024 * 1024 // 5MB
    },
    allowedTypes: {
      type: Array,
      default: () => ['image/jpeg', 'image/png', 'image/webp']
    },
    localMode: {
      type: Boolean,
      default: false
    }
  },
  emits: ['meta-image-uploaded', 'meta-image-removed', 'meta-image-changed'],
  data() {
    return {
      isDragOver: false,
      uploading: false,
      uploadProgress: 0,
      error: null,
      showImageViewer: false,
      localImageUrl: null,
      pendingFile: null
    };
  },
  computed: {
    currentImageUrl() {
      return this.localImageUrl || this.currentImage;
    },
    uploadHint() {
      const maxSizeMB = Math.round(this.maxSize / 1024 / 1024);
      const types = this.allowedTypes.map(type => type.split('/')[1].toUpperCase()).join(', ');
      return `Максимальний розмір: ${maxSizeMB}MB. Формати: ${types}`;
    }
  },
  methods: {
    triggerFileInput() {
      this.$refs.fileInput.click();
    },
    
    handleFileSelect(event) {
      const file = event.target.files[0];
      if (file) {
        this.processFile(file);
      }
    },
    
    handleDrop(event) {
      event.preventDefault();
      this.isDragOver = false;
      
      const files = event.dataTransfer.files;
      if (files.length > 0) {
        this.processFile(files[0]);
      }
    },
    
    async processFile(file) {
      this.error = null;
      
      // Валідація файлу
      const validation = imageService.validateImageFile(file, {
        maxSize: this.maxSize,
        allowedTypes: this.allowedTypes
      });
      
      if (!validation.isValid) {
        this.error = validation.errors.join(', ');
        return;
      }
      
      if (this.localMode) {
        await this.handleLocalMode(file);
      } else {
        await this.uploadFile(file);
      }
    },
    
    async handleLocalMode(file) {
      try {
        this.localImageUrl = await imageService.createImagePreview(file);
        this.pendingFile = file;
        
        this.$emit('meta-image-changed', {
          file,
          previewUrl: this.localImageUrl,
          isLocal: true
        });
      } catch (error) {
        this.error = 'Помилка створення превью зображення';
      }
    },
    
    async uploadFile(file) {
      if (!this.entityId) {
        this.error = 'ID сутності не вказано';
        return;
      }
      
      this.uploading = true;
      this.uploadProgress = 0;
      
      try {
        const response = await imageService.uploadMetaImage(
          this.entityType,
          this.entityId,
          file,
          (progress) => {
            this.uploadProgress = progress;
          }
        );
        
        this.localImageUrl = null;
        this.pendingFile = null;
        
        this.$emit('meta-image-uploaded', response.data);
        
      } catch (error) {
        this.error = error.message;
      } finally {
        this.uploading = false;
        this.uploadProgress = 0;
      }
    },
    
    removeImage() {
      if (this.localMode) {
        this.localImageUrl = null;
        this.pendingFile = null;
        this.$emit('meta-image-changed', null);
      } else {
        this.$emit('meta-image-removed');
      }
    },
    
    openImageViewer() {
      if (this.currentImageUrl) {
        this.showImageViewer = true;
      }
    },
    
    closeImageViewer() {
      this.showImageViewer = false;
    },
    
    async uploadPendingFile() {
      if (this.pendingFile && this.entityId) {
        await this.uploadFile(this.pendingFile);
      }
    },
    
    resetLocalChanges() {
      this.localImageUrl = null;
      this.pendingFile = null;
      this.error = null;
    }
  }
};
</script>

<style scoped>
.entity-meta-image-manager {
  width: 100%;
}

.meta-image-header {
  margin-bottom: 1rem;
}

.meta-image-container {
  position: relative;
  border: 2px dashed #17a2b8;
  border-radius: 8px;
  overflow: hidden;
}

.current-meta-image {
  padding: 1rem;
}

.meta-image-preview {
  position: relative;
  width: 100%;
  height: 200px;
  border-radius: 8px;
  overflow: hidden;
}

.meta-image {
  width: 100%;
  height: 100%;
  object-fit: cover;
  cursor: pointer;
}

.meta-image-overlay {
  position: absolute;
  top: 8px;
  right: 8px;
  display: flex;
  gap: 4px;
  opacity: 0;
  transition: opacity 0.3s;
}

.meta-image-preview:hover .meta-image-overlay {
  opacity: 1;
}

.meta-upload-zone {
  padding: 40px 20px;
  text-align: center;
  cursor: pointer;
  transition: all 0.3s;
  min-height: 200px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.meta-upload-zone:hover,
.meta-upload-zone.drag-over {
  border-color: #138496;
  background-color: #f8f9fa;
}

.upload-icon {
  font-size: 2rem;
  color: #17a2b8;
  margin: 0 0.5rem 1rem;
}

.upload-text {
  margin-bottom: 0.5rem;
  font-weight: 500;
  color: #17a2b8;
}

.upload-hint {
  font-size: 0.875rem;
  color: #6c757d;
  margin: 0;
}

.social-preview {
  border-top: 1px solid #dee2e6;
  padding-top: 1rem;
}

.social-card {
  border: 1px solid #dee2e6;
  border-radius: 8px;
  overflow: hidden;
  background: white;
  box-shadow: 0 2px 4px rgba(0,0,0,0.1);
}

.social-card-image {
  width: 100%;
  height: 120px;
  object-fit: cover;
}

.social-card-content {
  padding: 0.75rem;
}

.social-card-title {
  margin: 0 0 0.5rem;
  font-size: 0.9rem;
  font-weight: 600;
  color: #1a1a1a;
}

.social-card-description {
  margin: 0 0 0.5rem;
  font-size: 0.8rem;
  color: #666;
  line-height: 1.3;
}

.social-card-url {
  color: #17a2b8;
  font-size: 0.75rem;
}

.upload-progress {
  position: absolute;
  bottom: 0;
  left: 0;
  right: 0;
  background: rgba(255, 255, 255, 0.9);
  padding: 1rem;
}

.progress {
  height: 8px;
  margin-bottom: 0.5rem;
}

.progress-text {
  margin: 0;
  font-size: 0.875rem;
  text-align: center;
}

.modal {
  background-color: rgba(0, 0, 0, 0.5);
}
</style>
