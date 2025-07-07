<template>
  <div class="entity-image-manager">
    <div class="image-container">
      <!-- Поточне зображення -->
      <div v-if="currentImageUrl" class="current-image">
        <img 
          :src="currentImageUrl" 
          :alt="imageAlt"
          class="image-preview"
          @click="openImageViewer"
        />
        <div class="image-overlay">
          <button 
            type="button"
            class="btn btn-sm btn-danger"
            @click="removeImage"
            :disabled="uploading"
          >
            <i class="fas fa-trash"></i>
          </button>
          <button 
            type="button"
            class="btn btn-sm btn-primary"
            @click="openImageViewer"
          >
            <i class="fas fa-eye"></i>
          </button>
        </div>
      </div>

      <!-- Зона завантаження -->
      <div 
        v-else
        class="upload-zone"
        :class="{ 'drag-over': isDragOver }"
        @drop="handleDrop"
        @dragover.prevent="isDragOver = true"
        @dragleave="isDragOver = false"
        @click="triggerFileInput"
      >
        <div class="upload-content">
          <i class="fas fa-cloud-upload-alt upload-icon"></i>
          <p class="upload-text">
            Перетягніть зображення сюди або натисніть для вибору
          </p>
          <p class="upload-hint">
            {{ uploadHint }}
          </p>
        </div>
      </div>

      <!-- Прогрес завантаження -->
      <div v-if="uploading" class="upload-progress">
        <div class="progress">
          <div 
            class="progress-bar" 
            :style="{ width: uploadProgress + '%' }"
          ></div>
        </div>
        <p class="progress-text">Завантаження: {{ uploadProgress }}%</p>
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
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import imageService from '@/services/image.service';

export default {
  name: 'EntityImageManager',
  props: {
    entityType: {
      type: String,
      required: true,
      validator: (value) => ['user', 'product', 'category', 'company'].includes(value)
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
      default: 'Зображення'
    },
    maxSize: {
      type: Number,
      default: 5 * 1024 * 1024 // 5MB
    },
    allowedTypes: {
      type: Array,
      default: () => ['image/jpeg', 'image/png', 'image/gif', 'image/webp']
    },
    localMode: {
      type: Boolean,
      default: false // Якщо true, зображення зберігається локально до підтвердження
    }
  },
  emits: ['image-uploaded', 'image-removed', 'image-changed'],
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
        // Локальний режим - зберігаємо файл для пізнішого завантаження
        await this.handleLocalMode(file);
      } else {
        // Негайне завантаження
        await this.uploadFile(file);
      }
    },
    
    async handleLocalMode(file) {
      try {
        // Створюємо превью
        this.localImageUrl = await imageService.createImagePreview(file);
        this.pendingFile = file;
        
        this.$emit('image-changed', {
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
        const response = await imageService.uploadImage(
          this.entityType,
          this.entityId,
          file,
          (progress) => {
            this.uploadProgress = progress;
          }
        );
        
        this.localImageUrl = null;
        this.pendingFile = null;
        
        this.$emit('image-uploaded', response.data);
        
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
        this.$emit('image-changed', null);
      } else {
        this.$emit('image-removed');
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
    
    // Публічний метод для завантаження файлу (використовується в localMode)
    async uploadPendingFile() {
      if (this.pendingFile && this.entityId) {
        await this.uploadFile(this.pendingFile);
      }
    },
    
    // Публічний метод для скидання локальних змін
    resetLocalChanges() {
      this.localImageUrl = null;
      this.pendingFile = null;
      this.error = null;
    }
  }
};
</script>

<style scoped>
.entity-image-manager {
  width: 100%;
  max-width: 300px;
}

.image-container {
  position: relative;
  border: 2px dashed #dee2e6;
  border-radius: 8px;
  overflow: hidden;
}

.current-image {
  position: relative;
  width: 100%;
  height: 200px;
}

.image-preview {
  width: 100%;
  height: 100%;
  object-fit: cover;
  cursor: pointer;
}

.image-overlay {
  position: absolute;
  top: 8px;
  right: 8px;
  display: flex;
  gap: 4px;
  opacity: 0;
  transition: opacity 0.3s;
}

.current-image:hover .image-overlay {
  opacity: 1;
}

.upload-zone {
  padding: 40px 20px;
  text-align: center;
  cursor: pointer;
  transition: all 0.3s;
  min-height: 200px;
  display: flex;
  align-items: center;
  justify-content: center;
}

.upload-zone:hover,
.upload-zone.drag-over {
  border-color: #007bff;
  background-color: #f8f9fa;
}

.upload-icon {
  font-size: 3rem;
  color: #6c757d;
  margin-bottom: 1rem;
}

.upload-text {
  margin-bottom: 0.5rem;
  font-weight: 500;
}

.upload-hint {
  font-size: 0.875rem;
  color: #6c757d;
  margin: 0;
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
