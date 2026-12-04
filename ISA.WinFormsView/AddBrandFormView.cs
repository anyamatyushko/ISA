using System;
using System.Windows.Forms;
using ISA.Shared;
using static ISA.Shared.CarDto;

namespace ISA.WinFormsView
{
    public partial class AddBrandFormView : Form
    {
        public CarBrand SelectedBrand { get; private set; }
        public decimal EnteredPrice { get; private set; }

        public AddBrandFormView()
        {
            InitializeComponent();
        }

        private void OpenPriceForm(CarBrand brand)
        {
            AddPriceFormView addPriceForm = new AddPriceFormView();
            if (addPriceForm.ShowDialog() == DialogResult.OK)
            {
                SelectedBrand = brand;
                EnteredPrice = addPriceForm.EnteredPrice;

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void BMWButton_Click(object sender, EventArgs e) => OpenPriceForm(CarBrand.BMW);
        private void MersedesButton_Click(object sender, EventArgs e) => OpenPriceForm(CarBrand.Mercedes);
        private void VolvoButton_Click(object sender, EventArgs e) => OpenPriceForm(CarBrand.Volvo);
        private void AudiButton_Click(object sender, EventArgs e) => OpenPriceForm(CarBrand.Audi);
        private void VolkswagenButton_Click(object sender, EventArgs e) => OpenPriceForm(CarBrand.Volkswagen);
    }
}
