using AForge;
using AForge.Imaging.Filters;
using System;
using System.Collections.Generic;
using System.Drawing;

namespace AeroScenery.ImageProcessing
{
    public class ImageProcessingFilters
    {
        public void ApplyFilters(ImageProcessingSettings imageProcessingSettings, Bitmap bitmap)
        {
            var filters = this.GetFilterList(imageProcessingSettings);
            this.ApplyFilterList(filters, bitmap);
        }

        /// <summary>
        /// Preview chain: brightness, contrast, saturation and RGB, then snow cover, then sharpness and the remaining grade.
        /// Stitching still uses ApplyFilters until that step is enabled.
        /// </summary>
        public void ApplyPreviewFilters(ImageProcessingSettings imageProcessingSettings, Bitmap bitmap)
        {
            this.ApplyFilterList(this.GetBaseFilterList(imageProcessingSettings), bitmap);

            double snow = imageProcessingSettings.SnowGroundCover.GetValueOrDefault(0);
            if (snow > 0)
            {
                this.ApplyOne(new SnowGroundCoverFilter((float)snow), bitmap);
            }

            this.ApplyFilterList(this.GetRemainingFilterList(imageProcessingSettings), bitmap);

            double gamma = imageProcessingSettings.GammaAdjustment.GetValueOrDefault(1);
            if (Math.Abs(gamma - 1.0) > 0.0001)
            {
                this.ApplyOne(new GammaCorrection32bppFilter(gamma), bitmap);
            }

            double bleach = imageProcessingSettings.BleachAdjustment.GetValueOrDefault(0);
            if (bleach > 0)
            {
                this.ApplyOne(new BleachFilter((float)bleach), bitmap);
            }

            double vibrance = imageProcessingSettings.VibranceAdjustment.GetValueOrDefault(0);
            if (Math.Abs(vibrance) > 0.0001)
            {
                this.ApplyOne(new VibranceFilter((float)vibrance), bitmap);
            }
        }

        public IList<IFilter> GetFilterList(ImageProcessingSettings imageProcessingSettings)
        {
            var filterList = new List<IFilter>();

            // Brightness
            if (imageProcessingSettings.BrightnessAdjustment.Value != 0)
            {
                BrightnessCorrection filter = new BrightnessCorrection(imageProcessingSettings.BrightnessAdjustment.Value);
                filterList.Add(filter);
            }

            // Contrast
            if (imageProcessingSettings.ContrastAdjustment.Value != 0)
            {
                ContrastCorrection filter = new ContrastCorrection(imageProcessingSettings.ContrastAdjustment.Value);
                filterList.Add(filter);
            }

            // Saturation
            if (imageProcessingSettings.SaturationAdjustment.Value != 0)
            {
                // Only use 60% of the available correction range
                float adjustedValue = ((float)imageProcessingSettings.SaturationAdjustment.Value / 100) * 60;

                float value = (float)adjustedValue / 100;
                SaturationCorrection filter = new SaturationCorrection(value);
                filterList.Add(filter);
            }

            // Sharpness
            if (imageProcessingSettings.SharpnessAdjustment.Value != 0)
            {
                double sigma = 1.5;
                GaussianSharpen filter = new GaussianSharpen(sigma, imageProcessingSettings.SharpnessAdjustment.Value);
                filterList.Add(filter);
            }


            // Red, Green, Blue
            if (imageProcessingSettings.RedAdjustment.Value != 0 ||
                imageProcessingSettings.GreenAdjustment.Value != 0 ||
                imageProcessingSettings.BlueAdjustment.Value != 0)
            {
                LevelsLinear filter = new LevelsLinear();

                if (imageProcessingSettings.RedAdjustment.Value != 0)
                {
                    float val = ((float)imageProcessingSettings.RedAdjustment.Value / 100) * 255;

                    if (imageProcessingSettings.RedAdjustment.Value > 0)
                    {
                        var finalVal = 255 - (int)val;
                        filter.InRed = new IntRange(0, finalVal);
                    }
                    else
                    {
                        val = val * -1;
                        filter.InRed = new IntRange((int)val, 255);
                    }
                }

                if (imageProcessingSettings.GreenAdjustment.Value != 0)
                {
                    float val = ((float)imageProcessingSettings.GreenAdjustment.Value / 100) * 255;

                    if (imageProcessingSettings.GreenAdjustment.Value > 0)
                    {
                        var finalVal = 255 - (int)val;
                        filter.InGreen = new IntRange(0, finalVal);
                    }
                    else
                    {
                        val = val * -1;
                        filter.InGreen = new IntRange((int)val, 255);
                    }
                }

                if (imageProcessingSettings.BlueAdjustment.Value != 0)
                {
                    float val = ((float)imageProcessingSettings.BlueAdjustment.Value / 100) * 255;

                    if (imageProcessingSettings.BlueAdjustment.Value > 0)
                    {
                        var finalVal = 255 - (int)val;
                        filter.InBlue = new IntRange(0, finalVal);
                    }
                    else
                    {
                        val = val * -1;
                        filter.InBlue = new IntRange((int)val, 255);
                    }
                }

                filterList.Add(filter);
            }


            return filterList;
        }

        private IList<IFilter> GetBaseFilterList(ImageProcessingSettings imageProcessingSettings)
        {
            var filterList = new List<IFilter>();
            this.AddBrightnessContrastSaturation(imageProcessingSettings, filterList);
            this.AddRgb(imageProcessingSettings, filterList);
            return filterList;
        }

        private IList<IFilter> GetRemainingFilterList(ImageProcessingSettings imageProcessingSettings)
        {
            var filterList = new List<IFilter>();
            this.AddSharpness(imageProcessingSettings, filterList);
            return filterList;
        }

        private void AddBrightnessContrastSaturation(ImageProcessingSettings imageProcessingSettings, IList<IFilter> filterList)
        {
            if (imageProcessingSettings.BrightnessAdjustment.GetValueOrDefault(0) != 0)
            {
                filterList.Add(new BrightnessCorrection(imageProcessingSettings.BrightnessAdjustment.Value));
            }

            if (imageProcessingSettings.ContrastAdjustment.GetValueOrDefault(0) != 0)
            {
                filterList.Add(new ContrastCorrection(imageProcessingSettings.ContrastAdjustment.Value));
            }

            if (imageProcessingSettings.SaturationAdjustment.GetValueOrDefault(0) != 0)
            {
                float adjustedValue = ((float)imageProcessingSettings.SaturationAdjustment.Value / 100) * 60;
                float value = (float)adjustedValue / 100;
                filterList.Add(new SaturationCorrection(value));
            }
        }

        private void AddRgb(ImageProcessingSettings imageProcessingSettings, IList<IFilter> filterList)
        {
            IList<IFilter> fullList = this.GetFilterList(imageProcessingSettings);
            foreach (IFilter filter in fullList)
            {
                if (filter is LevelsLinear)
                {
                    filterList.Add(filter);
                }
            }
        }

        private void AddSharpness(ImageProcessingSettings imageProcessingSettings, IList<IFilter> filterList)
        {
            IList<IFilter> fullList = this.GetFilterList(imageProcessingSettings);
            foreach (IFilter filter in fullList)
            {
                if (filter is GaussianSharpen)
                {
                    filterList.Add(filter);
                }
            }
        }

        private void ApplyFilterList(IList<IFilter> filters, Bitmap bitmap)
        {
            foreach (IInPlaceFilter filter in filters)
            {
                this.ApplyOne(filter, bitmap);
            }
        }

        private void ApplyOne(IInPlaceFilter filter, Bitmap bitmap)
        {
            lock (bitmap)
            {
                filter.ApplyInPlace(bitmap);
            }
        }
    }
}
