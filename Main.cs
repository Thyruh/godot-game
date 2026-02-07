using Godot;
using System;

public partial class Main : Node2D
{
   private string _b = "Hello, World!";

   public override void _Ready()
   {
	  GD.Print(_b);
   }

   public override void _Process(double delta)
   {
   }
}
