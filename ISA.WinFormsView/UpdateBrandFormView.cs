using System;
using System.Windows.Forms;
using ISA.Shared;
using static ISA.Shared.CarDto;

namespace ISA.WinFormsView
{
    public partial class UpdateBrandFormView : Form
    {
        private readonly CarBrand _currentBrand;

        public CarBrand SelectedBrand { get; private set; }
        public decimal EnteredPrice { get; private set; }

  
        public UpdateBrandFormView(CarBrand currentBrand, decimal currentPrice)
        {
            InitializeComponent();
            _currentBrand = currentBrand;
        }

        private void OpenUpdatePriceForm(CarBrand newBrand)
        {
            UpdatePriceFormView updatePriceForm = new UpdatePriceFormView();

            if (updatePriceForm.ShowDialog() == DialogResult.OK)
            {
                SelectedBrand = newBrand;
                EnteredPrice = updatePriceForm.EnteredPrice;

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void UpdateBMWButton_Click(object sender, EventArgs e) => OpenUpdatePriceForm(CarBrand.BMW);
        private void UpdateMersedesButton_Click(object sender, EventArgs e) => OpenUpdatePriceForm(CarBrand.Mercedes);
        private void UpdateVolvoButton_Click(object sender, EventArgs e) => OpenUpdatePriceForm(CarBrand.Volvo);
        private void UpdateAudiButton_Click(object sender, EventArgs e) => OpenUpdatePriceForm(CarBrand.Audi);
        private void UpdateVolkswagenButton_Click(object sender, EventArgs e) => OpenUpdatePriceForm(CarBrand.Volkswagen);


        private void NextButton_Click(object sender, EventArgs e)
        {
            OpenUpdatePriceForm(_currentBrand);
        }
    }
}
