unit Unit1;

{$mode objfpc}{$H+}

interface

uses
  Classes, SysUtils, Forms, Controls, Graphics, Dialogs, DBGrids, StdCtrls,
  ZConnection, ZDataset, DB, ExtCtrls;

type
  TForm1 = class(TForm)
    ZConnection1: TZConnection;
    ZQueryTools: TZQuery;
    ZQueryClients: TZQuery;
    ZQueryRentals: TZQuery;
    DataSourceTools: TDataSource;
    DataSourceClients: TDataSource;
    DataSourceRentals: TDataSource;
    DBGridTools: TDBGrid;
    DBGridClients: TDBGrid;
    DBGridRentals: TDBGrid;
    PageControl1: TPageControl;
    TabSheet1: TTabSheet;
    TabSheet2: TTabSheet;
    TabSheet3: TTabSheet;
    Label1: TLabel;
    Label2: TLabel;
    Label3: TLabel;
    procedure FormCreate(Sender: TObject);
  private
    { private declarations }
  public
    { public declarations }
  end;

var
  Form1: TForm1;

implementation

{$R *.lfm}

procedure TForm1.FormCreate(Sender: TObject);
begin
  try
    // Настройка подключения к базе данных Firebird
    ZConnection1.Database := 'C:\BASE\Иванов_ИИ_zachet\TOOL_RENTAL.FDB';
    ZConnection1.User := 'SYSDBA';
    ZConnection1.Password := 'masterkey';
    ZConnection1.Protocol := 'firebird-2.5';
    ZConnection1.Connected := True;

    // Подключение инструментов
    ZQueryTools.Connection := ZConnection1;
    ZQueryTools.SQL.Text := 'SELECT * FROM ELECTRIC_TOOLS';
    ZQueryTools.Active := True;

    // Подключение клиентов
    ZQueryClients.Connection := ZConnection1;
    ZQueryClients.SQL.Text := 'SELECT * FROM CLIENTS';
    ZQueryClients.Active := True;

    // Подключение аренды
    ZQueryRentals.Connection := ZConnection1;
    ZQueryRentals.SQL.Text := 'SELECT * FROM RENTALS';
    ZQueryRentals.Active := True;

    // Подключение DataSource к DBGrid
    DataSourceTools.DataSet := ZQueryTools;
    DBGridTools.DataSource := DataSourceTools;

    DataSourceClients.DataSet := ZQueryClients;
    DBGridClients.DataSource := DataSourceClients;

    DataSourceRentals.DataSet := ZQueryRentals;
    DBGridRentals.DataSource := DataSourceRentals;

    // Настройка заголовков
    Caption := 'Система аренды электроинструментов';
    TabSheet1.Caption := 'Инструменты';
    TabSheet2.Caption := 'Клиенты';
    TabSheet3.Caption := 'Аренда';

    Label1.Caption := 'Электроинструменты';
    Label2.Caption := 'Клиенты';
    Label3.Caption := 'Аренда инструментов';

  except
    on E: Exception do
      ShowMessage('Ошибка подключения: ' + E.Message);
  end;
end;

end.
