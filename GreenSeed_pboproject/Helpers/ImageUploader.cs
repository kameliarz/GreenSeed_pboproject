using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GreenSeed_pboproject.Helpers {
    public abstract class ImageUploader {
        public abstract Image LoadImage();
    }

    public class MenambahFotoUploader : ImageUploader {
        private OpenFileDialog dialog = new OpenFileDialog()
        {
            Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp"
        };

        public override Image LoadImage() {
            if (dialog.ShowDialog() == DialogResult.OK) {
                return Image.FromFile(dialog.FileName);
            }
            return null;
        }
    }

    public class MengubahFotoUploader : ImageUploader {
        private byte[] existingImage;
        private OpenFileDialog dialog = new OpenFileDialog()
        {
            Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp"
        };

        public MengubahFotoUploader(byte[] existingImg) {
            this.existingImage = existingImg;
        }

        public override Image LoadImage() {
            if (dialog.ShowDialog() == DialogResult.OK) {
                return Image.FromFile(dialog.FileName);
            }

            if (existingImage != null) {
                return ImageHelper.BinaryToImage(existingImage);
            }

            return null;
        }
    }
}
