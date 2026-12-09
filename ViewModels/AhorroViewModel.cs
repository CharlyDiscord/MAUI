using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows.Input;
using Ahorro.Model;

namespace Ahorro.ViewModels
{
	public class AhorroViewModel : INotifyPropertyChanged
	{
		private string meta = "";
		private string ahorroActual = "";
		private string nuevaaportacion = "";
		private string categoria = "";
		private string mensaje = "";
		private string ahorrodisp = "";
		private string mostrarPorcentaje = "";

		public event PropertyChangedEventHandler PropertyChanged;

		public string Meta
		{
			get => meta;
			set
			{
				meta = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Meta)));
			}
		}

		public string AhorroActual
		{
			get => ahorroActual;
			set
			{
				ahorroActual = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AhorroActual)));
			}
		}

		public string Nuevaaportacion
		{
			get => nuevaaportacion;
			set
			{
				nuevaaportacion = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Nuevaaportacion)));
			}
		}

		public string Categoria
		{
			get => categoria;
			set
			{
				categoria = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Categoria)));
			}
		}

		public string Mensaje
		{
			get => mensaje;
			set
			{
				mensaje = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Mensaje)));
			}
		}
		public string AhorroDisp
		{
			get => ahorrodisp;
			set
			{
				ahorrodisp = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(AhorroDisp)));
			}
		}

		public string MostrarPorcentaje
		{
			get => mostrarPorcentaje;
			set
			{
				mostrarPorcentaje = value;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(MostrarPorcentaje)));
			}
		}

		public ICommand CalcularCommand { get; }
		public AhorroViewModel()
		{
			CalcularCommand = new Command(Calcular);
		}

		private void Calcular()
		{
			if (!double.TryParse(Meta, out double met) ||
				!double.TryParse(AhorroActual, out double aho) ||
				!double.TryParse(Nuevaaportacion, out double apor))
			{
				Mensaje = "Ingresa todos los datos";

				Categoria = "";
				return;
			}

			if (met < 0 || aho < 0 || apor < 0)
			{
				Mensaje = "La meta debe ser mayor que cero; el ahorro actual y la nueva aportación deben ser mayores o iguales que cero.";
				Categoria = "";
				return;
			}

			AhorroModel modelo = new AhorroModel();

			double saldo = modelo.CalcularAhorro(met, aho, apor);

			double porcentaje = modelo.Porcentaje(saldo, met);

			MostrarPorcentaje = porcentaje.ToString("F2") + "%";
			AhorroDisp = saldo.ToString("F2") + "$";
			Mensaje = "";

			if (porcentaje < 25)
				Categoria = "Inicial";
			else if (porcentaje < 50)
				Categoria = "En progreso";
			else if (porcentaje < 100)
				Categoria = "Avanzado";
			else
				Categoria = "Meta cumplida";
		}
	}
}